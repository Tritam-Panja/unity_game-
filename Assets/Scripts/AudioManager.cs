using UnityEngine;

/// <summary>
/// Manages looping background music and one-shot sound effects with separate volume controls.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Volumes")]
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.4f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.85f;

    [Header("Clips")]
    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip landClip;
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip goalClip;

    private AudioSource _musicSource;
    private AudioSource _sfxSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
        _musicSource.volume = musicVolume;

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.loop = false;
        _sfxSource.playOnAwake = false;
        _sfxSource.volume = sfxVolume;

        if (musicClip != null)
        {
            _musicSource.clip = musicClip;
            _musicSource.Play();
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (_musicSource != null) _musicSource.volume = musicVolume;
    }

    public void SetSfxVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (_sfxSource != null) _sfxSource.volume = sfxVolume;
    }

    public float MusicVolume => musicVolume;
    public float SfxVolume => sfxVolume;

    public void PlayJump() => PlaySfx(jumpClip);
    public void PlayLand() => PlaySfx(landClip);
    public void PlayCoin() => PlaySfx(coinClip);
    public void PlayDeath() => PlaySfx(deathClip);
    public void PlayHit() => PlaySfx(hitClip);
    public void PlayGoal() => PlaySfx(goalClip);

    private void PlaySfx(AudioClip clip)
    {
        if (clip != null && _sfxSource != null)
        {
            _sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }
}
