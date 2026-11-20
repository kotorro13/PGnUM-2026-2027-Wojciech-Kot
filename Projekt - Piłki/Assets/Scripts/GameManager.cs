using UnityEngine;
using TMPro;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

public class GameManager : MonoBehaviour
{
    [Header("Obiekty sceny")]
    public Camera gameCamera;
    public Ball greenBall;
    public Ball redBall;

    [Header("Teksty UI")]
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text endText;

    [Header("Ustawienia gry")]
    public float gameDuration = 30f;

    private int score;
    private float timeRemaining;
    private bool gameRunning = true;

    private void Start()
    {
        timeRemaining = gameDuration;

        if (gameCamera == null)
            gameCamera = Camera.main;

        if (gameCamera == null)
            Debug.LogError("GameManager: nie przypisano kamery i nie znaleziono kamery z tagiem MainCamera.");

        if (scoreText == null)
            Debug.LogError("GameManager: pole Score Text nie jest przypisane.");

        if (timerText == null)
            Debug.LogError("GameManager: pole Timer Text nie jest przypisane.");

        if (endText != null)
            endText.gameObject.SetActive(false);

        UpdateScoreText();
        UpdateTimerText();
    }

    private void Update()
    {
        if (!gameRunning)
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
        CheckInput();
    }

    private void CheckInput()
    {
#if ENABLE_INPUT_SYSTEM
        bool touchDetected = false;

        if (Touchscreen.current != null)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (touch.press.wasPressedThisFrame)
                {
                    touchDetected = true;
                    TryCatch(touch.position.ReadValue());
                }
            }
        }

        // Myszka służy do testowania w edytorze.
        if (!touchDetected &&
            Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryCatch(Mouse.current.position.ReadValue());
        }
#else
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (touch.phase == TouchPhase.Began)
                    TryCatch(touch.position);
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            TryCatch(Input.mousePosition);
        }
#endif
    }

    private void TryCatch(Vector2 screenPosition)
    {
        if (gameCamera == null)
            return;

        Debug.Log("GameManager: odebrano kliknięcie/dotyk.");

        Ray ray = gameCamera.ScreenPointToRay(screenPosition);

        // Sprawdzamy kolidery pod dotkniętym punktem.
        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            1000f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide
        );

        Ball closestBall = null;
        float closestDistance = float.MaxValue;

        foreach (RaycastHit hit in hits)
        {
            Ball hitBall = hit.collider.GetComponentInParent<Ball>();

            if (hitBall != null && hit.distance < closestDistance)
            {
                closestBall = hitBall;
                closestDistance = hit.distance;
            }
        }

        if (closestBall == null)
        {
            Debug.Log("GameManager: kliknięcie nie trafiło w piłkę.");
            return;
        }

        // Wyłączamy obiekt od razu, żeby nie dało się naliczyć punktów
        // ponownie przed wykonaniem Destroy.
        closestBall.gameObject.SetActive(false);

        score += closestBall.points;
        UpdateScoreText();

        Debug.Log("GameManager: złapano piłkę. Wynik: " + score);

        Destroy(closestBall.gameObject);
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Wynik: " + score;
    }

    private void UpdateTimerText()
    {
        if (timerText != null)
            timerText.text = "Czas: " + Mathf.CeilToInt(timeRemaining);
    }

        private void EndGame()
    {
        gameRunning = false;

        Ball[] allBalls = FindObjectsOfType<Ball>();

        foreach (Ball ball in allBalls)
        {
            ball.StopBall();
        }

        if (endText != null)
        {
            endText.text = "Koniec gry!\nWynik: " + score;
            endText.gameObject.SetActive(true);
        }
    }

}
