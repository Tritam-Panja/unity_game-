using UnityEngine;

/// <summary>
/// Trigger volume below the level that kills the player on contact.
/// </summary>
public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerGameOver();
        }
    }
}
