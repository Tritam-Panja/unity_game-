using UnityEngine;

/// <summary>
/// Triggers the win screen when the player reaches the goal flag.
/// </summary>
public class GoalTrigger : MonoBehaviour
{
    private bool _reached;

    private void OnTriggerEnter(Collider other)
    {
        if (_reached) return;
        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        _reached = true;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerWin();
        }
    }
}
