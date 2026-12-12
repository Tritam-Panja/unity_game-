using UnityEngine;

/// <summary>
/// Slowly drifts a cloud back and forth along the X axis for ambient motion.
/// </summary>
public class DriftingCloud : MonoBehaviour
{
    [SerializeField] private float driftDistance = 2.5f;
    [SerializeField] private float driftSpeed = 0.25f;

    private Vector3 _startPos;
    private float _phase;

    private void Start()
    {
        _startPos = transform.position;
        _phase = (_startPos.x + _startPos.z) * 0.2f;
    }

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * driftSpeed + _phase) * driftDistance;
        transform.position = _startPos + Vector3.right * offset;
    }
}
