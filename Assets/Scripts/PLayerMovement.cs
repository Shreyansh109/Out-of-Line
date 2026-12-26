using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;
using Unity.Cinemachine;

public class PlayerMovement : NetworkBehaviour
{
    private InputAction moveAction;
    private Vector2 inputVector;
    private Rigidbody2D rb;
    private Animator animator;
    private BoxCollider2D boxCollider;
    private AudioSource audioSource;
    bool isGrounded = false;
    bool isJumping = false;
    private bool isJetActive = false;
    private float currentJetFuel;
    //public InputActionReference flyAction; // Reference to the fly action

    [Header("Attack Settings")]
    PlayerAttack playerAttack;

    [Header("Flying Settings")]
    [SerializeField] private float flyForce = 8f;
    [SerializeField] private float maxFlySpeed = 8f;
    [SerializeField] private ParticleSystem jetSmoke;
    [SerializeField] private ThrustFuel thrustFuel; // Reference to the ThrustFuel ScriptableObject
    InputAction jetAction;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSourceSFX;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip landSound;
    [SerializeField] private AudioClip jetSound;
    private readonly NetworkVariable<float> replicatedRunVolume = new(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);

    private const int JumpSound = 0;
    private const int LandSound = 1;
    private const int JetStartSound = 2;
    private const int JetStopSound = 3;
    private bool isJetSoundPlaying;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        audioSource = GetComponent<AudioSource>();
        jetAction = GetComponent<PlayerInput>().actions["Jet"];
        playerAttack = GetComponentInChildren<PlayerAttack>();
        currentJetFuel = thrustFuel.FuelAmount;
        audioSource.volume = 0f;

    }

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner)
        {
            audioSource.volume = replicatedRunVolume.Value;
            return;
        }
        Move();
        //Flying();
        isGrounded = (
                        boxCollider.IsTouchingLayers(LayerMask.GetMask("Platform")) ||
                        boxCollider.IsTouchingLayers(LayerMask.GetMask("MovingPlatform")) ||
                        boxCollider.IsTouchingLayers(LayerMask.GetMask("InAirPlatform")) ||
                        boxCollider.IsTouchingLayers(LayerMask.GetMask("Tower"))
                    );
    }

    void FixedUpdate()
    {
        if (!IsOwner) return;
        Flying();
    }

    [SerializeField] private PlayerInput playerInput;
    private InputAction pauseMenuAction;

    public override void OnNetworkSpawn()
    {
        if (playerInput == null)
            playerInput = GetComponent<PlayerInput>();

        if (playerInput != null)
            playerInput.enabled = IsOwner;

        if (!IsOwner)
            return;

        if (playerInput == null)
        {
            Debug.LogError("PlayerInput is required to handle the pause menu.", this);
            return;
        }

        pauseMenuAction = playerInput.actions.FindAction("InGameMenu", false);
        if (pauseMenuAction == null)
        {
            Debug.LogError("The Player input actions do not contain an InGameMenu action.", this);
            return;
        }

        pauseMenuAction.performed += OnPauseMenuPerformed;

        PauseMenuScript pauseMenu = GetComponent<PauseMenuScript>();
        if (pauseMenu != null)
        {
            Transform[] sceneObjects = FindObjectsByType<Transform>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            Transform pauseMenuScreen = null;

            foreach (Transform sceneObject in sceneObjects)
            {
                if (sceneObject.gameObject.scene.IsValid() &&
                    sceneObject.name == "InGameMenuBGImg-Screen")
                {
                    pauseMenuScreen = sceneObject;
                    break;
                }
            }

            if (pauseMenuScreen == null)
                Debug.LogWarning("Could not find InGameMenuBGImg-Screen in the loaded scene.", this);
            else
                pauseMenu.BindPauseMenuUI(pauseMenuScreen.gameObject);
        }

        CinemachineCamera cinemachineCamera = FindFirstObjectByType<CinemachineCamera>();
        if (cinemachineCamera == null)
        {
            Debug.LogWarning("No CinemachineCamera found to follow the local player.", this);
            return;
        }

        cinemachineCamera.Follow = transform;
    }

    public override void OnNetworkDespawn()
    {
        if (pauseMenuAction != null)
        {
            pauseMenuAction.performed -= OnPauseMenuPerformed;
            pauseMenuAction = null;
        }
    }

    private void OnPauseMenuPerformed(InputAction.CallbackContext context)
    {
        GetComponent<PauseMenuScript>()?.TogglePauseMenu();
    }

    void OnMove(InputValue value)
    {
        Debug.Log($"{gameObject.name} | IsOwner: {IsOwner} | IsClient: {IsClient}");
        if (!IsOwner) return;
        inputVector = value.Get<Vector2>();
        // Handle movement logic here using inputVector
    }

    private void Move()
    {  
        if(!IsOwner) return; 
        float runVolume = Mathf.Abs(inputVector.x) * (isGrounded ? 1f : 0f);
        audioSource.volume = runVolume;
        if (!Mathf.Approximately(replicatedRunVolume.Value, runVolume))
            replicatedRunVolume.Value = runVolume;
        if (inputVector.x > 0)
        {
            gameObject.transform.localScale = new Vector3(1, 1, 1); // Face right
            animator.SetBool("isRunning", !jetAction.IsPressed());
        }
        else if (inputVector.x < 0)
        {
            gameObject.transform.localScale = new Vector3(-1, 1, 1); // Face left
            animator.SetBool("isRunning", !jetAction.IsPressed());
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
        rb.linearVelocityX = inputVector.x * 5f; // Adjust speed as needed
    }
    
    void Flying()
    {
        isJetActive = jetAction.IsPressed();
        //isJetActive = jetAction.action.IsPressed(); // Check if the jet action is pressed
        if (jetAction.IsPressed() && rb.linearVelocity.y < maxFlySpeed && currentJetFuel > 0f)
        {
            //print("Jetpack: " + isJetActive);
            animator.SetBool("isFlying", true);
            rb.AddForce(new Vector2(0f, flyForce), ForceMode2D.Impulse); // Apply upward force for flying
            UseFuel(); // Decrease fuel level when flying
            if (!isJetSoundPlaying)
            {
                isJetSoundPlaying = true;
                RequestSoundServerRpc(JetStartSound);
            }
        }
        else if(!jetAction.IsPressed() || currentJetFuel <= 0f)
        {
            RefillFuel(); // Refill fuel when not flying
            animator.SetBool("isFlying", false);
            if (isJetSoundPlaying)
            {
                isJetSoundPlaying = false;
                RequestSoundServerRpc(JetStopSound);
            }
        }

    }

    [Rpc(SendTo.Server)]
    private void RequestSoundServerRpc(int soundId)
    {
        PlaySoundClientRpc(soundId);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void PlaySoundClientRpc(int soundId)
    {
        switch (soundId)
        {
            case JumpSound:
                audioSourceSFX.PlayOneShot(jumpSound);
                break;
            case LandSound:
                audioSourceSFX.PlayOneShot(landSound);
                break;
            case JetStartSound:
                jetSmoke.Play();
                audioSourceSFX.clip = jetSound;
                audioSourceSFX.loop = true;
                audioSourceSFX.volume = 0.3f;
                audioSourceSFX.Play();
                break;
            case JetStopSound:
                jetSmoke.Stop();
                if (audioSourceSFX.clip == jetSound)
                {
                    audioSourceSFX.Stop();
                    audioSourceSFX.clip = null;
                    audioSourceSFX.loop = false;
                    audioSourceSFX.volume = 1f;
                }
                break;
        }
    }

    void OnJump(InputValue value)
    {
        if (!IsOwner){
           
            print("Not the owner, skipping jump input.");
            return;
        }
        if (value.isPressed && isGrounded)
        {
            rb.AddForce(new Vector2(0f, 1500f), ForceMode2D.Force); // Apply jump force
            animator.SetTrigger("Jump");
            RequestSoundServerRpc(JumpSound);
            isJumping = true;
        }
    }
    //LayerMask.LayerToName(collision.gameObject.layer) == "Platform"

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isGrounded = boxCollider.IsTouchingLayers(LayerMask.GetMask("Platform")) || boxCollider.IsTouchingLayers(LayerMask.GetMask("MovingPlatform"));
        if ((LayerMask.LayerToName(collision.gameObject.layer) == "Platform" || LayerMask.LayerToName(collision.gameObject.layer) == "MovingPlatform") && isJumping)
        {
            RequestSoundServerRpc(LandSound);
            isJumping = false;
        }
        if (LayerMask.LayerToName(collision.gameObject.layer) == "MovingPlatform" && isGrounded)
        {
            print("Collided with Moving Platform");
            transform.SetParent(collision.transform); // Set the player as a child of the moving platform
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (LayerMask.LayerToName(collision.gameObject.layer) == "MovingPlatform" && isJumping == false)
        {
            isJumping = false;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (LayerMask.LayerToName(collision.gameObject.layer) == "MovingPlatform")
        {
            transform.SetParent(null);
        }
    }

    void OnAttack(InputValue value)
    {
        if (value.isPressed)
        {
            playerAttack.Attack();
        }
    }

    public void UseFuel()
    {
        if (currentJetFuel > 0)
        {
            currentJetFuel -= Time.deltaTime*30; // Decrease fuel amount over time
            if (currentJetFuel < 0)
            {
                currentJetFuel = 0; // Ensure fuel amount doesn't go below zero
            }
        }
    }
    public void RefillFuel()
    {
        if (currentJetFuel < 100f)
        {
            currentJetFuel += Time.deltaTime*3; // Increase fuel amount by the specified amount
        }
    }

    public float GetCurrentFuel()
    {
        return currentJetFuel; // Return the current fuel amount
    }
}
