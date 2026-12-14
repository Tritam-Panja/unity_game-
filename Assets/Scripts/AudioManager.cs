using System.Collections;
using UnityEngine;

/// <summary>
/// Persistent audio and display settings manager supporting looping music,
/// crossfading ambient tracks with pause low-pass filtering, footsteps, and PlayerPrefs.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public const string MusicVolKey = "MusicVolume";
    public const string SfxVolKey = "SfxVolume";
    public const string AmbientVolKey = "AmbientVolume";
    public const string FullscreenKey = "Fullscreen";
    public const string QualityKey = "GraphicsQuality";
    public const string VSyncKey = "VSyncEnabled";
    public const string FpsLimitKey = "FpsLimitIndex"; // 0=30, 1=60, 2=Unlimited

    [Header("Volumes")]
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.4f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.85f;
    [Range(0f, 1f)] [SerializeField] private float ambientVolume = 0.35f;

    [Header("Clips")]
    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip landClip;
    [SerializeField] private AudioClip footstepClip;
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip goalClip;

    private AudioSource _musicSource;
    private AudioSource _sfxSource;
    private AudioSource _footstepSource;
    private AudioSource _ambSourceA;
    private AudioSource _ambSourceB;
    private AudioLowPassFilter _ambFilterA;
    private AudioLowPassFilter _ambFilterB;
    private bool _usingAmbA = true;
    private Coroutine _crossfadeRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load saved audio & graphics preferences (Medium=1 default quality)
        musicVolume = PlayerPrefs.GetFloat(MusicVolKey, musicVolume);
        sfxVolume = PlayerPrefs.GetFloat(SfxVolKey, sfxVolume);
        ambientVolume = PlayerPrefs.GetFloat(AmbientVolKey, ambientVolume);

        if (PlayerPrefs.HasKey(FullscreenKey))
        {
            Screen.fullScreen = PlayerPrefs.GetInt(FullscreenKey, 1) == 1;
        }

        int defaultQuality = Application.isMobilePlatform ? 0 : 1;
        int savedQuality = PlayerPrefs.GetInt(QualityKey, defaultQuality);
        int clampedQuality = Mathf.Clamp(savedQuality, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
        QualitySettings.SetQualityLevel(clampedQuality, true);

        int vsync = PlayerPrefs.GetInt(VSyncKey, 0);
        QualitySettings.vSyncCount = vsync;

#if UNITY_WEBGL && !UNITY_EDITOR
        int fpsIndex = PlayerPrefs.GetInt(FpsLimitKey, 2); // Unlimited (browser requestAnimationFrame) on WebGL
#else
        int fpsIndex = PlayerPrefs.GetInt(FpsLimitKey, 1);
#endif
        ApplyFpsLimit(fpsIndex);

        // Setup Music & SFX sources
        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
        _musicSource.volume = musicVolume;

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.loop = false;
        _sfxSource.playOnAwake = false;
        _sfxSource.volume = sfxVolume;

        _footstepSource = gameObject.AddComponent<AudioSource>();
        _footstepSource.loop = false;
        _footstepSource.playOnAwake = false;

        // Setup Dual Ambient sources for seamless crossfading + Pause low-pass filter
        SetupAmbientSource(out _ambSourceA, out _ambFilterA);
        SetupAmbientSource(out _ambSourceB, out _ambFilterB);

        if (musicClip != null)
        {
            _musicSource.clip = musicClip;
            _musicSource.Play();
        }
    }

    private void SetupAmbientSource(out AudioSource src, out AudioLowPassFilter lpf)
    {
        var child = new GameObject("AmbientChannel");
        child.transform.SetParent(transform, false);
        src = child.AddComponent<AudioSource>();
        src.loop = true;
        src.playOnAwake = false;
        src.ignoreListenerPause = true;
        src.volume = 0f;

        lpf = child.AddComponent<AudioLowPassFilter>();
        lpf.cutoffFrequency = 22000f;
    }

    public void PlayAmbient(AudioClip clip, float fadeDuration = 1.0f)
    {
        if (clip == null) return;
        AudioSource active = _usingAmbA ? _ambSourceA : _ambSourceB;
        if (active.isPlaying && active.clip == clip) return;

        if (_crossfadeRoutine != null) StopCoroutine(_crossfadeRoutine);
        _crossfadeRoutine = StartCoroutine(CrossfadeAmbientRoutine(clip, fadeDuration));
    }

    private IEnumerator CrossfadeAmbientRoutine(AudioClip nextClip, float duration)
    {
        AudioSource fadeOut = _usingAmbA ? _ambSourceA : _ambSourceB;
        AudioSource fadeIn = _usingAmbA ? _ambSourceB : _ambSourceA;
        _usingAmbA = !_usingAmbA;

        fadeIn.clip = nextClip;
        fadeIn.volume = 0f;
        fadeIn.Play();

        float startOutVol = fadeOut.volume;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / Mathf.Max(0.01f, duration));
            fadeIn.volume = ambientVolume * k;
            fadeOut.volume = Mathf.Lerp(startOutVol, 0f, k);
            yield return null;
        }

        fadeIn.volume = ambientVolume;
        fadeOut.volume = 0f;
        fadeOut.Stop();
        _crossfadeRoutine = null;
    }

    public void SetAmbientPaused(bool paused)
    {
        float freq = paused ? 700f : 22000f;
        if (_ambFilterA != null) _ambFilterA.cutoffFrequency = freq;
        if (_ambFilterB != null) _ambFilterB.cutoffFrequency = freq;
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (_musicSource != null) _musicSource.volume = musicVolume;
        PlayerPrefs.SetFloat(MusicVolKey, musicVolume);
        PlayerPrefs.Save();
    }

    public void SetSfxVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (_sfxSource != null) _sfxSource.volume = sfxVolume;
        PlayerPrefs.SetFloat(SfxVolKey, sfxVolume);
        PlayerPrefs.Save();
    }

    public void SetAmbientVolume(float volume)
    {
        ambientVolume = Mathf.Clamp01(volume);
        AudioSource active = _usingAmbA ? _ambSourceA : _ambSourceB;
        if (active != null && active.isPlaying && _crossfadeRoutine == null)
        {
            active.volume = ambientVolume;
        }
        PlayerPrefs.SetFloat(AmbientVolKey, ambientVolume);
        PlayerPrefs.Save();
    }

    public static void ApplyFpsLimit(int fpsIndex)
    {
        Application.targetFrameRate = fpsIndex switch
        {
            0 => 30,
            1 => 60,
            _ => -1
        };
    }

    public float MusicVolume => musicVolume;
    public float SfxVolume => sfxVolume;
    public float AmbientVolume => ambientVolume;

    public void PlayJump() => PlaySfx(jumpClip, 1f);
    public void PlayLand() => PlaySfx(landClip, 0.55f);
    public void PlayCoin() => PlaySfx(coinClip, 1f);
    public void PlayDeath() => PlaySfx(deathClip, 1f);
    public void PlayHit() => PlaySfx(hitClip, 1f);
    public void PlayGoal() => PlaySfx(goalClip, 1f);

    public void PlayFootstep()
    {
        if (footstepClip == null || _footstepSource == null) return;
        _footstepSource.pitch = Random.Range(0.92f, 1.08f);
        _footstepSource.PlayOneShot(footstepClip, sfxVolume * 0.28f);
    }

    private void PlaySfx(AudioClip clip, float scale)
    {
        if (clip != null && _sfxSource != null)
        {
            _sfxSource.PlayOneShot(clip, sfxVolume * scale);
        }
    }
}
