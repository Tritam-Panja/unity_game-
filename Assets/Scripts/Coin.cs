using UnityEngine;

/// <summary>
/// Collectible coin that rotates, bobs gently, spawns a pickup burst, and plays coin SFX.
/// </summary>
public class Coin : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 120f;
    [SerializeField] private float bobHeight = 0.15f;
    [SerializeField] private float bobSpeed = 2.5f;
    [SerializeField] private ParticleSystem pickupBurstPrefab;

    private Vector3 _startPos;
    private float _phaseOffset;
    private bool _collected;

    private void Start()
    {
        _startPos = transform.position;
        _phaseOffset = (transform.position.x + transform.position.z) * 0.5f;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        float yOffset = Mathf.Sin(Time.time * bobSpeed + _phaseOffset) * bobHeight;
        transform.position = _startPos + Vector3.up * yOffset;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_collected) return;
        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        _collected = true;
        if (pickupBurstPrefab != null)
        {
            Instantiate(pickupBurstPrefab, transform.position, Quaternion.identity);
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCoin();
        }
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(1);
        }
        gameObject.SetActive(false);
    }
}
