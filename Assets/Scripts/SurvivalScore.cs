using TMPro;
using UnityEngine;

public class SurvivalScore : MonoBehaviour
{
    public TMP_Text scoreText;
    public float pointsPerSecond = 1f;

    public float CurrentScore { get; private set; }

    private Health playerHealth;

    void Start()
    {
        playerHealth = FindObjectOfType<Health>();
        UpdateUI();
    }

    void Update()
    {
        if (playerHealth == null || playerHealth.CurrentHealth <= 0) return;

        CurrentScore += pointsPerSecond * Time.deltaTime;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {Mathf.FloorToInt(CurrentScore)}";
    }
}
