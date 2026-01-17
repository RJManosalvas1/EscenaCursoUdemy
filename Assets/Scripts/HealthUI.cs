using TMPro;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    public Health playerHealth;
    public TMP_Text healthText;

    void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged += UpdateUI;
    }

    void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateUI;
    }

    private void UpdateUI(int current, int max)
    {
        healthText.text = $"Vida: {current}/{max}";
    }
}
