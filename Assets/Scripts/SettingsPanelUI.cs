using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls music/SFX/ambient volume sliders, fullscreen, 4-tier quality dropdown,
/// VSync toggle, and FPS limit dropdown. Reusable in MainMenu and Pause menu.
/// </summary>
public class SettingsPanelUI : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider ambientSlider;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Dropdown qualityDropdown;
    [SerializeField] private Toggle vsyncToggle;
    [SerializeField] private Dropdown fpsDropdown;

    private void Awake()
    {
        if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusicChanged);
        if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        if (ambientSlider != null) ambientSlider.onValueChanged.AddListener(OnAmbientChanged);
        if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        if (qualityDropdown != null) qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        if (vsyncToggle != null) vsyncToggle.onValueChanged.AddListener(OnVSyncChanged);
        if (fpsDropdown != null) fpsDropdown.onValueChanged.AddListener(OnFpsLimitChanged);
    }

    private void OnEnable()
    {
        float musicVol = AudioManager.Instance != null
            ? AudioManager.Instance.MusicVolume
            : PlayerPrefs.GetFloat(AudioManager.MusicVolKey, 0.4f);
        float sfxVol = AudioManager.Instance != null
            ? AudioManager.Instance.SfxVolume
            : PlayerPrefs.GetFloat(AudioManager.SfxVolKey, 0.85f);
        float ambVol = AudioManager.Instance != null
            ? AudioManager.Instance.AmbientVolume
            : PlayerPrefs.GetFloat(AudioManager.AmbientVolKey, 0.35f);

        if (musicSlider != null) musicSlider.SetValueWithoutNotify(musicVol);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(sfxVol);
        if (ambientSlider != null) ambientSlider.SetValueWithoutNotify(ambVol);

        bool fs = PlayerPrefs.GetInt(AudioManager.FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(fs);

        int savedQ = PlayerPrefs.GetInt(AudioManager.QualityKey, 1);
        if (qualityDropdown != null) qualityDropdown.SetValueWithoutNotify(Mathf.Clamp(savedQ, 0, 3));

        bool vsync = PlayerPrefs.GetInt(AudioManager.VSyncKey, 0) == 1;
        if (vsyncToggle != null) vsyncToggle.SetIsOnWithoutNotify(vsync);

        int fpsIdx = PlayerPrefs.GetInt(AudioManager.FpsLimitKey, 1);
        if (fpsDropdown != null) fpsDropdown.SetValueWithoutNotify(Mathf.Clamp(fpsIdx, 0, 2));
    }

    private void OnMusicChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
        else PlayerPrefs.SetFloat(AudioManager.MusicVolKey, Mathf.Clamp01(value));
    }

    private void OnSfxChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
        else PlayerPrefs.SetFloat(AudioManager.SfxVolKey, Mathf.Clamp01(value));
    }

    private void OnAmbientChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetAmbientVolume(value);
        else PlayerPrefs.SetFloat(AudioManager.AmbientVolKey, Mathf.Clamp01(value));
    }

    private void OnFullscreenChanged(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt(AudioManager.FullscreenKey, isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void OnQualityChanged(int index)
    {
        int maxIdx = Mathf.Max(0, QualitySettings.names.Length - 1);
        int clamped = Mathf.Clamp(index, 0, maxIdx);
        QualitySettings.SetQualityLevel(clamped, true);
        PlayerPrefs.SetInt(AudioManager.QualityKey, clamped);
        PlayerPrefs.Save();
        QualityRuntimeApplier.ApplyToCurrentScene();
    }

    private void OnVSyncChanged(bool isOn)
    {
        QualitySettings.vSyncCount = isOn ? 1 : 0;
        PlayerPrefs.SetInt(AudioManager.VSyncKey, isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void OnFpsLimitChanged(int index)
    {
        int clamped = Mathf.Clamp(index, 0, 2);
        AudioManager.ApplyFpsLimit(clamped);
        PlayerPrefs.SetInt(AudioManager.FpsLimitKey, clamped);
        PlayerPrefs.Save();
    }
}
