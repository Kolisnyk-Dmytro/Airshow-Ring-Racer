using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public TextMeshProUGUI bestScoreText;

    void Start()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (bestScoreText != null)
            bestScoreText.text = "Best score: " + highScore;
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void OpenCustomization()
    {
        SceneManager.LoadScene(2);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}