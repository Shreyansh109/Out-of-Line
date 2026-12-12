using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PlayerNameTag : NetworkBehaviour
{
    [SerializeField] private TMP_Text nameLabel;

    public override void OnNetworkSpawn()
    {
        nameLabel.text = $"Player {OwnerClientId + 1}";
    }

    private void LateUpdate()
    {
        // Keep the text readable when the player turns around.
        Vector3 scale = nameLabel.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(transform.localScale.x);
        nameLabel.transform.localScale = scale;
    }
}