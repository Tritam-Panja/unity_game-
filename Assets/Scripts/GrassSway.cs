using UnityEngine;

/// <summary>
/// Gently sways grass props in the breeze using a lightweight sine wave.
/// </summary>
public class GrassSway : MonoBehaviour
{
    [SerializeField] private float swayAngle = 5f;
    [SerializeField] private float swaySpeed = 1.8f;

    private Quaternion _baseRot;
    private float _phase;

    private void Start()
    {
        _baseRot = transform.localRotation;
        _phase = (transform.position.x + transform.position.z) * 0.7f;
    }

    private void Update()
    {
        float angle = Mathf.Sin(Time.time * swaySpeed + _phase) * swayAngle;
        transform.localRotation = _baseRot * Quaternion.Euler(angle, 0f, angle * 0.5f);
    }
}
