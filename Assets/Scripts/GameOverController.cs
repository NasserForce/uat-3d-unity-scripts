using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverController : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        int hs = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + hs;
    }

    public void ReturnToMainMenu()
    {
        if (GameManager3D.Instance != null)
        {
            GameManager3D.Instance.currentLives = GameManager3D.Instance.startingLives;
            GameManager3D.Instance.score = 0;
        }

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
