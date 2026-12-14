using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controls the Main Menu, Level Select, Settings, and Credits panels.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Main Buttons")]
    [SerializeField] private GameObject continueButton;
    [SerializeField] private GameObject quitButton;

    [Header("Level Select (Levels 1-4)")]
    [SerializeField] private Button[] levelButtons;
    [SerializeField] private Text[] levelBestTexts;

    [Header("Credits")]
    [SerializeField] private Text creditsBodyText;
    [SerializeField] private TextAsset creditsFile;

    private void Awake()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ShowMainPanel();
        RefreshContinueButton();

#if UNITY_WEBGL && !UNITY_EDITOR
        if (quitButton != null) quitButton.SetActive(false);
#endif
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Platformer_Level1");
    }

    public void ContinueGame()
    {
        int highest = Mathf.Clamp(PlayerPrefs.GetInt(GameManager.HighestLevelKey, 1), 1, 4);
        SceneManager.LoadScene($"Platformer_Level{highest}");
    }

    public void LoadLevel(int levelNumber)
    {
        SceneManager.LoadScene($"Platformer_Level{Mathf.Clamp(levelNumber, 1, 4)}");
    }

    public void OpenLevelSelect()
    {
        SetActivePanel(levelSelectPanel);
        RefreshLevelSelect();
    }

    public void OpenSettings()
    {
        SetActivePanel(settingsPanel);
    }

    public void OpenCredits()
    {
        SetActivePanel(creditsPanel);
        if (creditsBodyText != null && creditsFile != null)
        {
            creditsBodyText.text = creditsFile.text;
        }
    }

    public void ShowMainPanel()
    {
        SetActivePanel(mainPanel);
        RefreshContinueButton();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void RefreshContinueButton()
    {
        if (continueButton == null) return;
        bool hasProgress = PlayerPrefs.GetInt(GameManager.HighestLevelKey, 1) > 1
                           || PlayerPrefs.HasKey("BestScore_Level1");
        continueButton.SetActive(hasProgress);
    }

    private void RefreshLevelSelect()
    {
        int unlocked = PlayerPrefs.GetInt(GameManager.HighestLevelKey, 1);
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int lvl = i + 1;
            bool isUnlocked = lvl <= unlocked;
            if (levelButtons[i] != null)
            {
                levelButtons[i].interactable = isUnlocked;
            }
            if (levelBestTexts != null && i < levelBestTexts.Length && levelBestTexts[i] != null)
            {
                if (!isUnlocked)
                {
                    levelBestTexts[i].text = "Locked";
                }
                else
                {
                    int bestScore = PlayerPrefs.GetInt($"BestScore_Level{lvl}", -1);
                    float bestTime = PlayerPrefs.GetFloat($"BestTime_Level{lvl}", -1f);
                    levelBestTexts[i].text = bestScore >= 0
                        ? $"Best: {bestScore}  |  {FormatTime(bestTime)}"
                        : "Unlocked (No Record)";
                }
            }
        }
    }

    private void SetActivePanel(GameObject target)
    {
        if (mainPanel != null) mainPanel.SetActive(target == mainPanel);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(target == levelSelectPanel);
        if (settingsPanel != null) settingsPanel.SetActive(target == settingsPanel);
        if (creditsPanel != null) creditsPanel.SetActive(target == creditsPanel);
    }

    private static string FormatTime(float seconds)
    {
        int mins = Mathf.FloorToInt(seconds / 60f);
        float secs = seconds % 60f;
        return $"{mins:00}:{secs:00.0}";
    }
}
