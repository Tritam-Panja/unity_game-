using UnityEngine;

/// <summary>
/// Triggers the scene's ambient audio crossfade and applies quality-level post-processing rules on scene load.
/// </summary>
public class LevelAudioStarter : MonoBehaviour
{
    [SerializeField] private AudioClip ambientClip;
    [SerializeField] private float fadeDuration = 1.0f;

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetAmbientPaused(false);
            if (ambientClip != null)
            {
                AudioManager.Instance.PlayAmbient(ambientClip, fadeDuration);
            }
        }
        QualityRuntimeApplier.ApplyToCurrentScene();
    }
}
