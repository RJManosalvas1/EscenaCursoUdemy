using TMPro;
using UnityEngine;

public class TimeScore : MonoBehaviour
{
    public TMP_Text scoreText;
    public float pointsPerSecond = 1f;

    private float score;
    private Health playerHealth;

    void Start()
    {
        playerHealth = FindObjectOfType<Health>();
        UpdateUI();
    }

    void Update()
    {
        if (playerHealth == null) return;
        if (playerHealth.CurrentHealth <= 0) return; // muerto: no suma

        score += pointsPerSecond * Time.deltaTime;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {Mathf.FloorToInt(score)}";
    }
}
