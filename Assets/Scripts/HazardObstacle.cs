using UnityEngine;

/// <summary>
/// Rotating hazard obstacle that sends the player back to the last checkpoint on touch.
/// </summary>
public class HazardObstacle : MonoBehaviour
{
    [SerializeField] private Vector3 rotateAxis = Vector3.up;
    [SerializeField] private float rotateSpeed = 95f;

    private void Update()
    {
        transform.Rotate(rotateAxis, rotateSpeed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerHitRespawn(other.transform.position);
        }
    }
}
