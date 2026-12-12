using UnityEngine;

/// <summary>
/// Saves the player's respawn position when touched.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Vector3 respawnOffset = new Vector3(0f, 0.5f, 0f);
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
    }
}
