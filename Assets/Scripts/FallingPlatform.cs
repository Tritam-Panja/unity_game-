using System.Collections;
using UnityEngine;

/// <summary>
/// Shakes for 0.5s when stepped on, falls away, and respawns after a short delay.
/// </summary>
public class FallingPlatform : MonoBehaviour
{
    [SerializeField] private float shakeDuration = 0.5f;
    [SerializeField] private float shakeMagnitude = 0.08f;
    [SerializeField] private float fallSpeed = 12f;
    [SerializeField] private float fallDuration = 0.8f;
    [SerializeField] private float respawnDelay = 3.0f;

    private Vector3 _startPos;
    private Collider[] _colliders;
    private Renderer[] _renderers;
    private WaitForSeconds _respawnWait;
    private bool _triggered;

    private void Awake()
    {
        _startPos = transform.position;
        _colliders = GetComponentsInChildren<Collider>();
        _renderers = GetComponentsInChildren<Renderer>();
        _respawnWait = new WaitForSeconds(respawnDelay);
    }

    public void TriggerFall()
    {
        if (_triggered) return;
        _triggered = true;
        StartCoroutine(FallRoutine());
    }

    private IEnumerator FallRoutine()
    {
        // Shake warning
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            Vector2 jitter = Random.insideUnitCircle * shakeMagnitude;
            transform.position = _startPos + new Vector3(jitter.x, 0f, jitter.y);
            yield return null;
        }
        transform.position = _startPos;

        // Disable colliders and drop visually
        foreach (var c in _colliders) c.enabled = false;
        float fallElapsed = 0f;
        while (fallElapsed < fallDuration)
        {
            fallElapsed += Time.deltaTime;
            transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
            yield return null;
        }

        foreach (var r in _renderers) r.enabled = false;
        yield return _respawnWait;

        // Respawn platform
        transform.position = _startPos;
        foreach (var r in _renderers) r.enabled = true;
        foreach (var c in _colliders) c.enabled = true;
        _triggered = false;
    }
}
