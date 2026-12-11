using UnityEngine;
using UnityEngine.UI;

public class ThrustProgressBar : MonoBehaviour
{
    private Image progressBarImage;
    [SerializeField] private GameObject Player; // Reference to the Player object
    private PlayerMovement playerMovement;

    void Start()
    {
        progressBarImage = GetComponent<Image>();
        if (Player != null)
            playerMovement = Player.GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerMovement == null)
        {
            PlayerMovement[] players = FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None);
            foreach (PlayerMovement candidate in players)
            {
                if (candidate.IsOwner)
                {
                    playerMovement = candidate;
                    break;
                }
            }
        }

        if (playerMovement != null)
            progressBarImage.fillAmount = Mathf.Clamp01(playerMovement.GetCurrentFuel() / 100f);
    }
}
