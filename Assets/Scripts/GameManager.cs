using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Manages level HUD, score/coins/timer, checkpoint respawn, Pause menu,
/// PlayerPrefs saving, and Win / Next Level / Restart / Main Menu progression.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public const string HighestLevelKey = "HighestUnlockedLevel";

    [Header("Level Settings")]
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private int totalLevels = 4;

    [Header("HUD & Win UI")]
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private Text winTitleText;
    [SerializeField] private Text winScoreText;
    [SerializeField] private Text winCoinsText;
    [SerializeField] private Text winTimeText;
    [SerializeField] private Text winBestText;
    [SerializeField] private GameObject newBestLabel;
    [SerializeField] private GameObject nextLevelButton;

    [Header("Pause & Mobile UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseSettingsPanel;
    [SerializeField] private GameObject mobileControlsPanel;

    [Header("References & Effects")]
    [SerializeField] private PlayerController player;
    [SerializeField] private ThirdPersonCamera followCamera;
    [SerializeField] private ParticleSystem hitBurstPrefab;

    private int _score;
    private int _coinsCollected;
    private int _totalCoins;
    private float _elapsedTime;
    private bool _hasWon;
    private bool _isPaused;
    private Vector3 _respawnPosition;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        EffectPool.Clear();
        SetGameplayCursor();

        _totalCoins = FindObjectsByType<Coin>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;

        if (player != null) _respawnPosition = player.transform.position;
        if (winPanel != null) winPanel.SetActive(false);
        if (newBestLabel != null) newBestLabel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(false);
        RefreshMobileControlsVisibility();
        UpdateScoreUI();
    }

    private void Update()
    {
        if (!_hasWon && !_isPaused)
        {
            _elapsedTime += Time.deltaTime;
            if (mobileControlsPanel != null && !mobileControlsPanel.activeSelf && ShouldShowMobileControls())
            {
                mobileControlsPanel.SetActive(true);
            }
        }

        if (!_hasWon && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (pauseSettingsPanel != null && pauseSettingsPanel.activeSelf)
            {
                ClosePauseSettings();
            }
            else if (_isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (AudioManager.Instance != null) AudioManager.Instance.SetAmbientPaused(false);
    }

    public void AddScore(int amount)
    {
        if (_hasWon) return;
        _score += amount;
        _coinsCollected += amount;
        UpdateScoreUI();
    }

    public void SetCheckpoint(Vector3 position)
    {
        _respawnPosition = position;
    }

    public void TriggerGameOver()
    {
        if (_hasWon) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayDeath();
        if (followCamera != null) followCamera.TriggerShake(0.25f, 0.25f);
        if (player != null) player.RespawnAt(_respawnPosition);
    }

    public void TriggerHitRespawn(Vector3 hitPosition)
    {
        if (_hasWon) return;
        if (hitBurstPrefab != null) EffectPool.Spawn(hitBurstPrefab, hitPosition + Vector3.up * 0.5f);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();
        if (followCamera != null) followCamera.TriggerShake(0.22f, 0.24f);
        if (player != null) player.RespawnAt(_respawnPosition);
    }

    public void PauseGame()
    {
        if (_hasWon || _isPaused) return;
        _isPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (AudioManager.Instance != null) AudioManager.Instance.SetAmbientPaused(true);
        SetMenuCursor();
        if (player != null) player.SetFrozen(true);
        if (pausePanel != null) pausePanel.SetActive(true);
        if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(false);
        if (mobileControlsPanel != null) mobileControlsPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        if (!_isPaused) return;
        _isPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (AudioManager.Instance != null) AudioManager.Instance.SetAmbientPaused(false);
        SetGameplayCursor();
        if (player != null) player.SetFrozen(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(false);
        RefreshMobileControlsVisibility();
    }

    public void OpenPauseSettings()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(true);
    }

    public void ClosePauseSettings()
    {
        if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void TriggerWin()
    {
        if (_hasWon) return;
        _hasWon = true;
        _isPaused = false;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(false);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGoal();
        if (mobileControlsPanel != null) mobileControlsPanel.SetActive(false);
        if (player != null) player.SetFrozen(true);

        string scoreKey = $"BestScore_Level{levelNumber}";
        string timeKey = $"BestTime_Level{levelNumber}";

        int prevBestScore = PlayerPrefs.GetInt(scoreKey, -1);
        float prevBestTime = PlayerPrefs.GetFloat(timeKey, float.MaxValue);

        bool isNewBest = false;
        int bestScore = prevBestScore;
        if (_score > prevBestScore)
        {
            bestScore = _score;
            PlayerPrefs.SetInt(scoreKey, bestScore);
            isNewBest = true;
        }

        float bestTime = prevBestTime;
        if (_elapsedTime < prevBestTime)
        {
            bestTime = _elapsedTime;
            PlayerPrefs.SetFloat(timeKey, bestTime);
            isNewBest = true;
        }

        int unlocked = PlayerPrefs.GetInt(HighestLevelKey, 1);
        int nextUnlock = Mathf.Min(levelNumber + 1, totalLevels);
        if (nextUnlock > unlocked)
        {
            PlayerPrefs.SetInt(HighestLevelKey, nextUnlock);
        }
        PlayerPrefs.Save();

        bool isFinalLevel = levelNumber >= totalLevels;
        if (winTitleText != null)
        {
            winTitleText.text = isFinalLevel ? "You Finished the Game!" : "Level Complete!";
        }
        if (nextLevelButton != null)
        {
            nextLevelButton.SetActive(!isFinalLevel);
        }
        if (winScoreText != null) winScoreText.text = $"Final Score: {_score}";
        if (winCoinsText != null) winCoinsText.text = $"Coins: {_coinsCollected} / {_totalCoins}";
        if (winTimeText != null) winTimeText.text = $"Time: {FormatTime(_elapsedTime)}";
        if (winBestText != null) winBestText.text = $"Best Score: {bestScore}  |  Best Time: {FormatTime(bestTime)}";
        if (newBestLabel != null) newBestLabel.SetActive(isNewBest);

        if (winPanel != null) winPanel.SetActive(true);
        SetMenuCursor();
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (levelNumber < totalLevels)
        {
            SceneManager.LoadScene($"Platformer_Level{levelNumber + 1}");
        }
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SetMenuCursor();
        SceneManager.LoadScene("MainMenu");
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Level {levelNumber}  |  Score: {_score}  |  Coins: {_coinsCollected} / {_totalCoins}";
        }
    }

    private static void SetMenuCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private static void SetGameplayCursor()
    {
        if (ShouldShowMobileControls())
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void RefreshMobileControlsVisibility()
    {
        if (mobileControlsPanel != null)
        {
            mobileControlsPanel.SetActive(ShouldShowMobileControls());
        }
    }

    private static bool ShouldShowMobileControls()
    {
        return Application.isMobilePlatform || Touchscreen.current != null;
    }

    private static string FormatTime(float seconds)
    {
        int mins = Mathf.FloorToInt(seconds / 60f);
        float secs = seconds % 60f;
        return $"{mins:00}:{secs:00.0}";
    }
}
