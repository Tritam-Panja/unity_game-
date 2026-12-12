using UnityEngine;

/// <summary>
/// Simple patrolling enemy that walks back and forth on a platform.
/// Jumping on its head defeats it and bounces the player; side contact respawns the player.
/// </summary>
public class PatrolEnemy : MonoBehaviour
{
    [SerializeField] private Vector3 patrolOffset = new Vector3(2.2f, 0f, 0f);
    [SerializeField] private float speed = 2.2f;
    [SerializeField] private float stompHeightOffset = 0.35f;
    [SerializeField] private float bounceHeight = 1.9f;
    [SerializeField] private ParticleSystem defeatBurstPrefab;

    private Vector3 _startPos;
    private Vector3 _pointA;
    private Vector3 _pointB;
    private bool _movingToB = true;
    private bool _defeated;

    private void Start()
    {
        _startPos = transform.position;
        _pointA = _startPos - patrolOffset;
        _pointB = _startPos + patrolOffset;
    }

    private void Update()
    {
        if (_defeated) return;

        Vector3 target = _movingToB ? _pointB : _pointA;
        Vector3 toTarget = target - transform.position;
        if (toTarget.sqrMagnitude < 0.02f)
        {
            _movingToB = !_movingToB;
            return;
        }

        Vector3 dir = toTarget.normalized;
        transform.position += dir * (speed * Time.deltaTime);
        if (dir.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_defeated) return;

        var player = other.GetComponent<PlayerController>();
        if (player == null) return;

        // Head stomp check: player is above enemy center and descending/jumping onto it
        if (player.transform.position.y > transform.position.y + stompHeightOffset && player.VerticalVelocity <= 1.0f)
        {
            _defeated = true;
            if (defeatBurstPrefab != null)
            {
                Instantiate(defeatBurstPrefab, transform.position + Vector3.up * 0.4f, Quaternion.identity);
            }
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayCoin();
            }
            player.Bounce(bounceHeight);
            gameObject.SetActive(false);
        }
        else if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerHitRespawn(player.transform.position);
        }
    }
}
