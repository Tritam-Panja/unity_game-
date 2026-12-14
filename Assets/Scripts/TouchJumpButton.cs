using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// On-screen jump button supporting press and release events for variable jump height.
/// </summary>
public class TouchJumpButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private bool _pressedThisFrame;
    private bool _releasedThisFrame;

    public void OnPointerDown(PointerEventData eventData)
    {
        _pressedThisFrame = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _releasedThisFrame = true;
    }

    public bool ConsumePressed()
    {
        bool val = _pressedThisFrame;
        _pressedThisFrame = false;
        return val;
    }

    public bool ConsumeReleased()
    {
        bool val = _releasedThisFrame;
        _releasedThisFrame = false;
        return val;
    }

    private void OnDisable()
    {
        _pressedThisFrame = false;
        _releasedThisFrame = false;
    }
}
