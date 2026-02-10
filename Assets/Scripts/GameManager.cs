using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("HUD")]
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI scoreText;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverScoreText;

    [Header("Pause UI")]
    public GameObject pausePanel;

    [Header("Properties")]
    public float baseSpeed = 20f;

    private int ringsPassed = 0;
    private AirplaneController plane;
    private RingSpawner ringSpawner;
    private int highScore = 0;
    private bool isPaused = false;

    void Awake()
    {
        Instance = this;
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (pausePanel) pausePanel.SetActive(false);
        ShowHUD(true);
    }

    void Start()
    {
        // Получаем контроллер от PlayerSpawner
        plane = PlayerSpawner.PlayerController;

        // Или ищем если спавнер не найден (fallback)
        if (plane == null)
        {
            plane = FindFirstObjectByType<AirplaneController>();
        }

        ringSpawner = FindFirstObjectByType<RingSpawner>();

        if (plane != null)
            plane.AddForwardSpeed(baseSpeed - plane.moveSpeed);
    }

    void Update()
    {
        if (plane == null) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        if (!isPaused && (gameOverPanel == null || !gameOverPanel.activeSelf))
        {
            if (speedText) speedText.text = "Speed: " + plane.moveSpeed.ToString("F0") + " km/h";
            if (scoreText) scoreText.text = "Score: " + ringsPassed;
        }
    }

    public void PassRing(Ring ring)
    {
        ringsPassed++;
        highScore = Mathf.Max(highScore, ringsPassed);

        if (plane != null)
        {
            plane.AddForwardSpeed(ring.forwardIncrease);
            plane.AddLateralSpeed(ring.lateralIncrease);
        }

        if (ringSpawner != null)
        {
            ringSpawner.IncreaseDistance(2f);
            if (ringsPassed % 5 == 0)
                ringSpawner.IncreaseMovingSpeed(0.1f);
        }
    }

    public void GameOver()
    {
        int globalHighScore = PlayerPrefs.GetInt("HighScore", 0);
        if (highScore > globalHighScore)
            PlayerPrefs.SetInt("HighScore", highScore);

        if (gameOverScoreText != null)
            gameOverScoreText.text = "Score: " + ringsPassed;

        ShowHUD(false);
        Time.timeScale = 0f;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    private void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            ShowHUD(false);
            Time.timeScale = 0f;
            if (pausePanel) pausePanel.SetActive(true);
        }
        else
        {
            ShowHUD(true);
            Time.timeScale = 1f;
            if (pausePanel) pausePanel.SetActive(false);
        }
    }

    public void ResumePause()
    {
        TogglePause();
    }

    public void MainMenuFromPause()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void TryAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    private void ShowHUD(bool show)
    {
        if (speedText) speedText.gameObject.SetActive(show);
        if (scoreText) scoreText.gameObject.SetActive(show);
    }
}