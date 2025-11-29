using UnityEngine;
using UnityEngine.SceneManagement; // for reloading scenes

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private AudioSource loseSoundClip;

    [Header("UI")]
    public GameObject gameOverPanel;    // assign in Inspector
    public GameObject pausePanel;      // assign in Inspector

    bool isGameOver = false;

    void Awake()
    {
        // Simple singleton pattern for easy access
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // Optional: DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Make sure game is running and UI is hidden at start
        Time.timeScale = 1f;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void Lose()
    {
        if (isGameOver) return;

        isGameOver = true;
        Time.timeScale = 0f; // pause the game

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        loseSoundClip = GetComponent<AudioSource>();
        if (loseSoundClip != null)
        {
            loseSoundClip.Play();
        }
    }

    // Called by "Try Again" button
    public void Retry()
    {
        Time.timeScale = 1f;
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }

    // Called by "Quit" button
    public void QuitToMenu()
    {
        Time.timeScale = 1f;

        // Option 1: load main menu scene (recommended)
        // SceneManager.LoadScene("MainMenu");

        // Option 2: for now, just quit the app
        Application.Quit();

        // Note: in the editor, Application.Quit() does nothing.
        // You can add:
        // #if UNITY_EDITOR
        // UnityEditor.EditorApplication.isPlaying = false;
        // #endif
    }
}
