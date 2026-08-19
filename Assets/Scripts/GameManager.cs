using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public bool isGameOver = false;
    public bool hasStarted = false;
    public GameObject gameOverPanel;
    public GameObject startPanel;
    public TextMeshProUGUI countdownText;

    public GameObject scoreTextObj;
    public GameObject highScoreTextObj;
    public GameObject timerTextObj;

    public TextMeshProUGUI timerText;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI finalTimeText;

    void Awake()
    {
        instance = this;
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        StartCoroutine(CountdownThenStart());
    }

    System.Collections.IEnumerator CountdownThenStart()
    {
        countdownText.gameObject.SetActive(true);

        yield return StartCoroutine(AnimateCountdownNumber("3"));
        yield return StartCoroutine(AnimateCountdownNumber("2"));
        yield return StartCoroutine(AnimateCountdownNumber("1"));
        yield return StartCoroutine(AnimateCountdownNumber("Go!"));

        countdownText.gameObject.SetActive(false);

        // Show gameplay UI now
        scoreTextObj.SetActive(true);
        highScoreTextObj.SetActive(true);
        timerTextObj.SetActive(true);

        // NOW unfreeze the game and let it start
        Time.timeScale = 1f;
        hasStarted = true;
    }

    System.Collections.IEnumerator AnimateCountdownNumber(string number)
    {
        countdownText.text = number;
        countdownText.transform.localScale = Vector3.zero;
        countdownText.transform.rotation = Quaternion.Euler(0, 0, -15f);

        // Flash color
        Color[] flashColors = { Color.yellow, Color.white, new Color(1f, 0.5f, 0f) };
        countdownText.color = flashColors[Random.Range(0, flashColors.Length)];

        float duration = 0.4f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            countdownText.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * 1.5f, t);
            countdownText.transform.rotation = Quaternion.Lerp(Quaternion.Euler(0,0,-15f), Quaternion.identity, t);
            yield return null;
        }

        countdownText.transform.localScale = Vector3.one * 1.5f;
        countdownText.transform.rotation = Quaternion.identity;
        yield return new WaitForSecondsRealtime(0.3f);

        elapsed = 0f;
        while (elapsed < 0.2f)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / 0.2f;
            countdownText.transform.localScale = Vector3.Lerp(Vector3.one * 1.5f, Vector3.one, t);
            yield return null;
        }
    }

    public void GameOver()
    {
        CameraShake.instance.Shake();
        isGameOver = true;
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);

        finalScoreText.text = "Score: " + ScoreManager.score.ToString();
        finalTimeText.text = "Time: " + timerText.text;

        scoreTextObj.SetActive(false);
        highScoreTextObj.SetActive(false);
        timerTextObj.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}