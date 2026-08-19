using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static int score = 0;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public AudioSource audioSource;
    public AudioClip pointSound;

    void Start()
    {
        score = 0;
        UpdateScoreText();
        ShowHighScore();
    }

    public void AddPoint()
    {
        score++;
        UpdateScoreText();

        if (audioSource != null && pointSound != null)
        {
            audioSource.PlayOneShot(pointSound);
        }

        // Check and save new high score immediately
        int savedHigh = PlayerPrefs.GetInt("HighScore", 0);
        if (score > savedHigh)
        {
            PlayerPrefs.SetInt("HighScore", score);
            ShowHighScore();
        }
    }

    public void AddBonusPoints(int amount)
    {
        score += amount;
        UpdateScoreText();

        int savedHigh = PlayerPrefs.GetInt("HighScore", 0);
        if (score > savedHigh)
        {
            PlayerPrefs.SetInt("HighScore", score);
            ShowHighScore();
        }
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score.ToString();
    }

    void ShowHighScore()
    {
        int savedHigh = PlayerPrefs.GetInt("HighScore", 0);
        if (highScoreText != null)
        {
            highScoreText.text = "Highscore: " + savedHigh.ToString();
        }
    }
}