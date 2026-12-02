
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int currentLevel = 1;
    public RockSpawner spawner;

    [Header("HUD")]
    public TMP_Text levelText;
    public TMP_Text timerText;
    public TMP_Text scoreText;

    [Header("Game Over Panel")]
    public GameObject gameOverPanel;
    public TMP_Text gameOverScoreText;

    [Header("Level Complete Panel")]
    public GameObject levelCompletePanel;
    public TMP_Text levelCompleteText;
    public TMP_Text levelCompleteScoreText;

    [Header("You Win Panel")]
    public GameObject youWinPanel;
    public TMP_Text youWinScoreText;

    [Header("Audio")]
    public AudioClip backgroundMusicClip;
    public AudioClip rockHitSound;
    public AudioClip gameOverSound;
    public AudioClip levelCompleteSound;
    public AudioClip youWinSound;
    private AudioSource audioSource;

    public float levelDuration = 15f;
    private float timer = 0f;
    private bool levelActive = true;
    private int score = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        score = 0;

        currentLevel = PlayerPrefs.GetInt("SelectedLevel", 1);

        SetLevelDifficulty();
        HideAllPanels();
        Debug.Log("Selected Level = " + currentLevel);

        // Set up and play background music
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null && backgroundMusicClip != null)
        {
            audioSource.clip = backgroundMusicClip;
            audioSource.loop = true;
            audioSource.volume = 1f;
            audioSource.spatialBlend = 0f;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioSource or backgroundMusicClip missing!");
        }
    }

    void Update()
    {
        if (!levelActive) return;

        timer += Time.deltaTime;
        score = (int)timer * currentLevel;

        if (timerText != null)
        {
            float remaining = levelDuration - timer;
            timerText.text = "Time: " + Mathf.CeilToInt(remaining).ToString();
        }

        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (timer >= levelDuration)
        {
            levelActive = false;
            if (currentLevel >= 5)
                ShowYouWin();
            else
                ShowLevelComplete();
        }
    }

    // ─── GAME OVER ───────────────────────────────────────────
    public void PlayerHit()
    {
        levelActive = false;

        // Stop music → play rock hit → then game over sound
        if (audioSource != null) audioSource.Stop();
        if (rockHitSound != null)
            AudioSource.PlayClipAtPoint(rockHitSound,
                Camera.main.transform.position);

        // Delay game over sound slightly so rock hit plays first
        Invoke("PlayGameOverSound", 0.6f);

        Time.timeScale = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (gameOverScoreText != null)
                gameOverScoreText.text = "Score: " + score;
        }
    }

    void PlayGameOverSound()
    {
        if (gameOverSound != null)
            AudioSource.PlayClipAtPoint(gameOverSound,
                Camera.main.transform.position);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        currentLevel = 1;
        score = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ─── LEVEL COMPLETE ──────────────────────────────────────
    void ShowLevelComplete()
    {
        // Stop music → play level complete jingle
        if (audioSource != null) audioSource.Stop();
        if (levelCompleteSound != null)
            AudioSource.PlayClipAtPoint(levelCompleteSound,
                Camera.main.transform.position);

        Time.timeScale = 0f;

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            if (levelCompleteText != null)
                levelCompleteText.text = "Level " + currentLevel + " Complete!";
            if (levelCompleteScoreText != null)
                levelCompleteScoreText.text = "Score: " + score;
        }
    }

    public void ContinueToNextLevel()
    {
        Time.timeScale = 1f;
        currentLevel++;
        timer = 0f;
        levelActive = true;
        levelCompletePanel.SetActive(false);

        // Restart background music for next level
        if (audioSource != null && backgroundMusicClip != null)
        {
            audioSource.clip = backgroundMusicClip;
            audioSource.loop = true;
            audioSource.Play();
        }

        SetLevelDifficulty();
    }

    public void StopGame()
    {
        Time.timeScale = 1f;
        if (audioSource != null) audioSource.Stop();
        Debug.Log("Player chose to stop. Final Score: " + score);
    }

    public void RestartFromLevelOne()
    {
        Time.timeScale = 1f;
        currentLevel = 1;
        score = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ─── YOU WIN ─────────────────────────────────────────────
    void ShowYouWin()
    {
        // Stop music → play epic win fanfare
        if (audioSource != null) audioSource.Stop();
        if (youWinSound != null)
            AudioSource.PlayClipAtPoint(youWinSound,
                Camera.main.transform.position);

        Time.timeScale = 0f;

        if (youWinPanel != null)
        {
            youWinPanel.SetActive(true);
            if (youWinScoreText != null)
                youWinScoreText.text = "Final Score: " + score;
        }
    }

    // ─── HELPERS ─────────────────────────────────────────────
    void HideAllPanels()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
        if (youWinPanel != null) youWinPanel.SetActive(false);
    }

    void SetLevelDifficulty()
    {
        if (spawner != null)
        {
            spawner.spawnRate = Mathf.Max(0.6f, 2.5f - (currentLevel - 1) * 0.5f);
            spawner.numberOfRocks = currentLevel + 1;
        }

        if (levelText != null)
            levelText.text = "Level " + currentLevel;
    }
}