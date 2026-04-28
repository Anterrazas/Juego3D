using UnityEngine;
using TMPro;

public class HighScoreManager : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;
    private int highScore;

    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "HighScore: " + highScore;
    }

    public void GuardarScore(int scoreActual)
    {
        if (scoreActual > highScore)
        {
            PlayerPrefs.SetInt("HighScore", scoreActual);
            PlayerPrefs.Save();
        }
    }
}
