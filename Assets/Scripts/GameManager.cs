using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("HUD UI")]
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public float baseSpeed = 20f;

    private int ringsPassed = 0;
    private AirplaneController plane;
    private RingSpawner ringSpawner;
    private float nextRingZ = 100f;
    private const float missTolerance = 20f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        plane = Object.FindFirstObjectByType<AirplaneController>();
        ringSpawner = Object.FindFirstObjectByType<RingSpawner>();

        if (plane != null)
        {
            plane.AddForwardSpeed(baseSpeed - plane.moveSpeed);
        }

        if (ringSpawner != null)
        {
            nextRingZ = ringSpawner.startDistance;
        }
    }

    void Update()
    {
        if (plane == null) return;

        if (speedText) speedText.text = "Speed: " + plane.moveSpeed.ToString("F0") + " km/h";
        if (scoreText) scoreText.text = "Rings: " + ringsPassed;
    }

    public void PassRing(Ring ring)
    {
        ringsPassed++;
        if (plane != null)
        {
            plane.AddForwardSpeed(ring.forwardIncrease);
            plane.AddLateralSpeed(ring.lateralIncrease);
        }

        if (ringSpawner != null)
        {
            ringSpawner.IncreaseDistance(2f);

            if (ringsPassed % 5 == 0 && ringsPassed > 0)
            {
                ringSpawner.IncreaseMovingSpeed(0.1f);
            }
        }
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        if (gameOverPanel) gameOverPanel.SetActive(true);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}