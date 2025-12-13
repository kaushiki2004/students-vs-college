using UnityEngine;
using UnityEngine.SceneManagement; // for reloading scenes

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private AudioSource loseSoundClip;

    [Header("UI")]
    public GameObject gameOverPanel;    // assign in Inspector
    public GameObject pausePanel;       // assign in Inspector

    [Header("Level / Waves")]
    public spawnEnemy spawner;             // assign in Inspector
    public GameObject levelCompletePanel;    // assign in Inspector (win / next level canvas)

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

    void OnEnable()   // NEW: subscribe to spawner events
    {
        if (spawner != null)
        {
            spawner.OnWaveCompleted += HandleWaveCompleted;
        }
    }

    void OnDisable()  // NEW: unsubscribe to avoid leaks
    {
        if (spawner != null)
        {
            spawner.OnWaveCompleted -= HandleWaveCompleted;
        }
    }

    void Start()
    {
        // Make sure game is running and UI is hidden at start
        Time.timeScale = 1f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);   // NEW: hide win panel at start

        // Start the first wave for this scene
        if (spawner != null)
        {
            spawner.StartWave(1);  // each scene is treated as "level 1" of that scene
        }
    }

    // Called when all enemies for this wave are spawned AND dead
    void HandleWaveCompleted(int finishedLevel)   // NEW
    {
        if (isGameOver) return;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        // Pause game while player sees "Level Complete"
        Time.timeScale = 0f;
    }

    // Called by "Next Level" button on the levelCompletePanel
    public void OnNextLevelButton()   // NEW
    {
        if (isGameOver) return;

        // Unpause before loading next scene
        Time.timeScale = 1f;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        // Get current scene index and load the next one
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        // Safety: if there's no next scene, you can choose what to do
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            // No next scene – for now, just reload current or go to main menu
            // SceneManager.LoadScene("MainMenu");
            SceneManager.LoadScene(currentIndex);
        }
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

        // This already reloads the same scene: ✅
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
        
        // #endif
    }
}
