using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerAttack : NetworkBehaviour
{

    [Header("Animation")]
    [SerializeField] private Animator animator;

    [Header("Audio")]
    AudioSource audioSource;
    [SerializeField] AudioClip swordSwingSound;
    [SerializeField] AudioClip swordHitSound;
    bool isEnemyInRange = false;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Attack()
    {
        if (!IsOwner) return;
        animator.SetTrigger("Attack");
        if (isEnemyInRange && !animator.GetCurrentAnimatorStateInfo(0).IsName("Flying"))
        {
            audioSource.clip =  swordHitSound;
            audioSource.Play();
            
        }
        else
        {
            if(!animator.GetCurrentAnimatorStateInfo(0).IsName("Flying"))
            {
                audioSource.clip = swordSwingSound;
                audioSource.Play();
            }
        }
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Player"))
        {
            isEnemyInRange = true;
            
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Enemy"))
        {
            isEnemyInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Enemy"))
        {
            isEnemyInRange = false;
        }
    }
}
