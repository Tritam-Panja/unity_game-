using System.Collections;
using UnityEngine;

/// <summary>
/// Saves the player's respawn position and plays a visible pop + particle burst when activated.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Vector3 respawnOffset = new Vector3(0f, 0.5f, 0f);
    [SerializeField] private ParticleSystem activateBurstPrefab;
    private bool _activated;

    private void OnTriggerEnter(Collider other)
    {
        if (_activated) return;
        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        _activated = true;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetCheckpoint(transform.position + respawnOffset);
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGoal();
        }
        if (activateBurstPrefab != null)
        {
            EffectPool.Spawn(activateBurstPrefab, transform.position + Vector3.up * 0.9f);
        }
        StartCoroutine(PopRoutine());
    }

    private IEnumerator PopRoutine()
    {
        Vector3 baseScale = transform.localScale;
        Vector3 peakScale = baseScale * 1.35f;
        float t = 0f;
        while (t < 0.15f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(baseScale, peakScale, t / 0.15f);
            yield return null;
        }
        t = 0f;
        while (t < 0.2f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(peakScale, baseScale * 1.12f, t / 0.2f);
            yield return null;
        }
        transform.localScale = baseScale * 1.12f;
    }
}
