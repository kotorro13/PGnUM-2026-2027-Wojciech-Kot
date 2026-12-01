using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Ustawienia gry")]
    [SerializeField] private float gameDuration = 30f;
    [SerializeField] private int pointsPerApple = 1;

    [Header("Elementy UI")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text summaryText;
    [SerializeField] private GameObject summaryPanel;

    private float timeRemaining;
    private int score;
    private int applesCollected;
    private bool gameEnded;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        timeRemaining = gameDuration;

        if (summaryPanel != null)
            summaryPanel.SetActive(false);

        UpdateTimerText();
        UpdateScoreText();
    }

    private void Update()
    {
        if (gameEnded)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateTimerText();
            EndGame();
            return;
        }

        UpdateTimerText();
    }

    public void AppleCollected()
    {
        if (gameEnded)
            return;

        applesCollected++;
        score += pointsPerApple;
        UpdateScoreText();
    }

    private void UpdateTimerText()
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = $"Czas: 00:{seconds:00}";
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = $"Punkty: {score}";
    }

    private void EndGame()
    {
        gameEnded = true;

        if (summaryText != null)
        {
            summaryText.text =
                $"Koniec gry!\n\n" +
                $"Wynik: {score} punktów\n" +
                $"Zebrane jabłka: {applesCollected}";
        }

        if (summaryPanel != null)
            summaryPanel.SetActive(true);

        // Zatrzymuje ruch jeża i fizykę po zakończeniu gry.
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
