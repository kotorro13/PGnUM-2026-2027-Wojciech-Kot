using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Prefabrykaty jabłek")]
    [SerializeField] private GameObject goodApplePrefab;
    [SerializeField] private GameObject badApplePrefab;

    [Header("Ustawienia rozgrywki")]
    [SerializeField] private float gameDuration = 30f;
    [SerializeField] private float spawnInterval = 0.8f;
    [SerializeField, Range(0f, 1f)] private float badAppleChance = 0.25f;
    [SerializeField] private float spawnMargin = 0.5f;
    [SerializeField] private float spawnAboveScreen = 0.5f;
    [SerializeField] private Camera gameCamera;

    [Header("Teksty UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timerText;

    [Header("Grafika końca gry")]
    [SerializeField] private Image gameOverImage;

    private int score;
    private float timeLeft;
    private float spawnTimer;
    private bool gameRunning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (gameCamera == null)
        {
            gameCamera = Camera.main;
        }
    }

    private void Start()
    {
        score = 0;
        timeLeft = gameDuration;
        spawnTimer = spawnInterval;
        gameRunning = true;

        if (gameOverImage != null)
        {
            gameOverImage.gameObject.SetActive(false);
        }

        UpdateUI();
    }

    private void Update()
    {
        if (!gameRunning)
        {
            return;
        }

        timeLeft -= Time.deltaTime;
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnApple();
            spawnTimer = spawnInterval;
        }

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame();
        }

        UpdateUI();
    }

    public void CatchApple(bool isBad)
    {
        if (!gameRunning)
        {
            return;
        }

        if (isBad)
        {
            score = Mathf.Max(0, score - 1);
        }
        else
        {
            score += 1;
        }

        UpdateUI();
    }

    private void SpawnApple()
    {
        if (gameCamera == null ||
            goodApplePrefab == null ||
            badApplePrefab == null)
        {
            return;
        }

        float depth = -gameCamera.transform.position.z;

        float leftEdge = gameCamera.ViewportToWorldPoint(
            new Vector3(0f, 0f, depth)).x;

        float rightEdge = gameCamera.ViewportToWorldPoint(
            new Vector3(1f, 0f, depth)).x;

        float topEdge = gameCamera.ViewportToWorldPoint(
            new Vector3(0f, 1f, depth)).y;

        float minX = leftEdge + spawnMargin;
        float maxX = rightEdge - spawnMargin;

        if (minX > maxX)
        {
            minX = leftEdge;
            maxX = rightEdge;
        }

        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(
            randomX,
            topEdge + spawnAboveScreen,
            0f);

        bool spawnBadApple = Random.value < badAppleChance;

        GameObject prefab = spawnBadApple
            ? badApplePrefab
            : goodApplePrefab;

        Instantiate(prefab, spawnPosition, Quaternion.identity);
    }

    private void EndGame()
    {
        gameRunning = false;

        if (gameOverImage != null)
        {
            gameOverImage.gameObject.SetActive(true);
        }
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Wynik: " + score;
        }

        if (timerText != null)
        {
            timerText.text = "Czas: " + Mathf.CeilToInt(timeLeft);
        }
    }
}
