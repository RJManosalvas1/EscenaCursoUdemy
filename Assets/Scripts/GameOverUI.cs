using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public GameObject gameOverPanel;
    public TMP_Text topScoresText;

    public SurvivalScore survivalScore; // arrastra tu componente aquí

    private bool shown = false;

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }


    public void ShowGameOver()
    {
        if (shown) return;
        shown = true;

        int finalScore = survivalScore != null ? Mathf.FloorToInt(survivalScore.CurrentScore) : 0;

        // Guardar score en Top3
        HighScoreManager.SubmitScore(finalScore);

        // Mostrar Top 3
        int[] top = HighScoreManager.GetTop3();
        if (topScoresText != null)
        {
            topScoresText.text =
                $"Top Scores:\n" +
                $"1) {top[0]}\n" +
                $"2) {top[1]}\n" +
                $"3) {top[2]}";
        }

        // Mostrar panel y pausar
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void TryAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
