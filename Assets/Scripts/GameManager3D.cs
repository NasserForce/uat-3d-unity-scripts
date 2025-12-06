using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager3D : MonoBehaviour
{
    public static GameManager3D Instance { get; private set; }

    [Header("Player Settings")]
    public int startingLives = 3;
    [HideInInspector] public int currentLives;

    [Header("Score Settings")]
    [HideInInspector] public int score;
    [HideInInspector] public int highScore;

    // Reference to UI controller
    private GameUIController ui;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load persistent high score once
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    private void Start()
    {
        // Find UI and initialize it
        ui = Object.FindFirstObjectByType<GameUIController>();
        ResetRun();

        if (ui != null)
        {
            ui.UpdateLives(currentLives);
            ui.UpdateScore(score);
        }
    }

    // If you change scenes and recreate UI, call this after scene load
    public void RefreshUIReference()
    {
        ui = Object.FindFirstObjectByType<GameUIController>();
        if (ui != null)
        {
            ui.UpdateLives(currentLives);
            ui.UpdateScore(score);
        }
    }

    // Called when starting a new play session (from Main Menu or Start)
    public void ResetRun()
    {
        currentLives = startingLives;
        score = 0;

        if (ui != null)
        {
            ui.UpdateLives(currentLives);
            ui.UpdateScore(score);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;

        if (ui != null)
            ui.UpdateScore(score);

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }

    // Call this when the player dies (health reaches 0 or collision with lethal object)
    public void OnPlayerDeath()
    {
        currentLives--;

        if (ui != null)
            ui.UpdateLives(currentLives);

        if (currentLives > 0)
        {
            // Respawn player at origin
            var player = Object.FindFirstObjectByType<ShipPawn3D>();
            if (player != null)
            {
                var t = player.transform;
                t.position = Vector3.zero;
                t.rotation = Quaternion.identity;

                var rb = player.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
            }

            // Restore UI if a new Canvas spawned
            RefreshUIReference();
        }
        else
        {
            // Out of lives → go to GameOver scene
            SceneManager.LoadScene("GameOver");
        }
    }

    // Optional helper to quit from menus
    public void QuitGame()
    {
        Application.Quit();
    }
}
