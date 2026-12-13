using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : NetworkBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Image healthFill;

    private readonly NetworkVariable<float> currentHealth = new(
        100f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            currentHealth.Value = maxHealth;

        currentHealth.OnValueChanged += UpdateBar;
        UpdateBar(currentHealth.Value, currentHealth.Value);
    }

    public override void OnNetworkDespawn()
    {
        currentHealth.OnValueChanged -= UpdateBar;
    }

    // Call this on the server when this player takes damage.
    public void TakeDamage(float amount)
    {
        if (!IsServer || amount <= 0f)
            return;

        currentHealth.Value = Mathf.Max(0f, currentHealth.Value - amount);
    }

    private void UpdateBar(float previousHealth, float newHealth)
    {
        if (healthFill != null)
            healthFill.fillAmount = newHealth / maxHealth;
    }
}