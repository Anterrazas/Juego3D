using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public float score;

    public HighScoreManager highScoreManager;

    void Update()
    {
        score += Time.deltaTime * 10;
        scoreText.text = "Score: " + Mathf.FloorToInt(score);
    }

    public void GameOver()
    {
        if (highScoreManager != null)
        {
            highScoreManager.GuardarScore(Mathf.FloorToInt(score));
        }
    }
}
