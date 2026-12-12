using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Tracks score, coins, elapsed time, checkpoint respawn, hit respawn, and the Win screen.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("HUD & Win UI")]
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private Text winScoreText;
    [SerializeField] private Text winCoinsText;
    [SerializeField] private Text winTimeText;

    [Header("References & Effects")]
    [SerializeField] private PlayerController player;
    [SerializeField] private ThirdPersonCamera followCamera;
    [SerializeField] private ParticleSystem hitBurstPrefab;

    private int _score;
    private int _totalCoins;
    private float _elapsedTime;
    private bool _hasWon;
    private Vector3 _respawnPosition;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        _totalCoins = FindObjectsByType<Coin>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;

        if (player != null)
        {
            _respawnPosition = player.transform.position;
        }
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
        UpdateScoreUI();
    }

    private void Update()
    {
        if (!_hasWon)
        {
            _elapsedTime += Time.deltaTime;
        }
    }

    public void AddScore(int amount)
    {
        if (_hasWon) return;
        _score += amount;
        UpdateScoreUI();
    }

    public void SetCheckpoint(Vector3 position)
    {
        _respawnPosition = position;
    }

    /// <summary>
    /// Respawns the player after falling into the KillZone while preserving score.
    /// </summary>
    public void TriggerGameOver()
    {
        if (_hasWon) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayDeath();
        if (followCamera != null) followCamera.TriggerShake(0.25f, 0.25f);
        if (player != null) player.RespawnAt(_respawnPosition);
    }

    /// <summary>
    /// Respawns the player after hitting a hazard or enemy side with a hit sound and burst.
    /// </summary>
    public void TriggerHitRespawn(Vector3 hitPosition)
    {
        if (_hasWon) return;
        if (hitBurstPrefab != null) Instantiate(hitBurstPrefab, hitPosition + Vector3.up * 0.5f, Quaternion.identity);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();
        if (followCamera != null) followCamera.TriggerShake(0.22f, 0.24f);
        if (player != null) player.RespawnAt(_respawnPosition);
    }

    /// <summary>
    /// Stops gameplay and displays the Win panel with score, coin count, and time taken.
    /// </summary>
    public void TriggerWin()
    {
        if (_hasWon) return;
        _hasWon = true;

        if (AudioManager.Instance != null) AudioManager.Instance.PlayGoal();
        if (player != null) player.SetFrozen(true);

        if (winScoreText != null) winScoreText.text = $"Final Score: {_score}";
        if (winCoinsText != null) winCoinsText.text = $"Coins: {_score} / {_totalCoins}";
        if (winTimeText != null)
        {
            int mins = Mathf.FloorToInt(_elapsedTime / 60f);
            float secs = _elapsedTime % 60f;
            winTimeText.text = $"Time: {mins:00}:{secs:00.0}";
        }

        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {_score}";
        }
    }
}
