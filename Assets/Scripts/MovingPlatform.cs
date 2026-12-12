using UnityEngine;

/// <summary>
/// Moves a platform smoothly back and forth along an offset and exposes per-frame Delta
/// so CharacterController can ride it without sliding or jittering.
/// </summary>
[DefaultExecutionOrder(-10)]
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 moveOffset = new Vector3(4f, 0f, 0f);
    [SerializeField] private float speed = 0.5f;
    [SerializeField] private float phaseOffset = 0f;

    public Vector3 Delta { get; private set; }

    private Vector3 _startPos;
    private Vector3 _prevPos;

    private void Start()
    {
        _startPos = transform.position;
        _prevPos = _startPos;
    }

    private void Update()
    {
        _prevPos = transform.position;
        float t = 0.5f - 0.5f * Mathf.Cos((Time.time * speed + phaseOffset) * Mathf.PI * 2f);
        transform.position = _startPos + moveOffset * t;
        Delta = transform.position - _prevPos;
    }
}
