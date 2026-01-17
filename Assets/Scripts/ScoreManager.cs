using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("UI")]
    public TMP_Text scoreText;

    public int Score { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void AddScore(int amount)
    {
        Score += amount;
        if (scoreText != null)
            scoreText.text = $"Puntuación: {Score}";
    }

    public void ResetScore()
    {
        Score = 0;
        if (scoreText != null)
            scoreText.text = $"Puntuación: {Score}";
    }
}
