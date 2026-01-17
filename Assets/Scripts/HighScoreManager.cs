using System.Linq;
using UnityEngine;

public static class HighScoreManager
{
    private const string K1 = "HS1";
    private const string K2 = "HS2";
    private const string K3 = "HS3";

    public static int[] GetTop3()
    {
        return new int[]
        {
            PlayerPrefs.GetInt(K1, 0),
            PlayerPrefs.GetInt(K2, 0),
            PlayerPrefs.GetInt(K3, 0)
        };
    }

    public static void SubmitScore(int score)
    {
        int[] scores = GetTop3();
        scores = scores.Append(score).OrderByDescending(x => x).Take(3).ToArray();

        PlayerPrefs.SetInt(K1, scores[0]);
        PlayerPrefs.SetInt(K2, scores[1]);
        PlayerPrefs.SetInt(K3, scores[2]);
        PlayerPrefs.Save();
    }
}
