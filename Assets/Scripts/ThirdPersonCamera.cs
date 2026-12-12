using UnityEngine;

/// <summary>
/// Smooth third-person follow camera with platform collision avoidance and death shake.
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Follow")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4.2f, -6.2f);
    [SerializeField] private float smoothTime = 0.12f;
    [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.1f, 0f);

    [Header("Collision")]
    [SerializeField] private float collisionRadius = 0.3f;
    [SerializeField] private float minDistance = 1.5f;
    [SerializeField] private LayerMask collisionMask = ~0;

    private Vector3 _velocity;
    private Vector3 _smoothedAnchor;
    private float _shakeTimer;
    private float _shakeDuration;
    private float _shakeMagnitude;

    private void Start()
    {
        if (target != null)
        {
            _smoothedAnchor = target.position;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        _smoothedAnchor = Vector3.SmoothDamp(_smoothedAnchor, target.position, ref _velocity, smoothTime);
        Vector3 lookTarget = _smoothedAnchor + lookAtOffset;
        Vector3 desiredPos = _smoothedAnchor + offset;

        // Pull camera closer if geometry blocks the line of sight
        Vector3 dir = desiredPos - lookTarget;
        float desiredDist = dir.magnitude;
        if (desiredDist > 0.001f)
        {
            Vector3 dirNorm = dir / desiredDist;
            if (Physics.SphereCast(lookTarget, collisionRadius, dirNorm, out RaycastHit hit, desiredDist, collisionMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform != target && !hit.transform.IsChildOf(target))
                {
                    float clampedDist = Mathf.Max(minDistance, hit.distance - collisionRadius * 0.5f);
                    desiredPos = lookTarget + dirNorm * clampedDist;
                }
            }
        }

        // Apply damped camera shake if active
        if (_shakeTimer > 0f)
        {
            _shakeTimer -= Time.deltaTime;
            float damper = Mathf.Clamp01(_shakeTimer / Mathf.Max(0.001f, _shakeDuration));
            desiredPos += Random.insideUnitSphere * (_shakeMagnitude * damper);
        }

        transform.position = desiredPos;
        transform.LookAt(lookTarget);
    }

    public void TriggerShake(float duration = 0.25f, float magnitude = 0.22f)
    {
        _shakeDuration = duration;
        _shakeTimer = duration;
        _shakeMagnitude = magnitude;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target != null)
        {
            _smoothedAnchor = target.position;
        }
    }
}
