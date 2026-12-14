using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// On-screen virtual joystick for touch/mobile movement.
/// Computes input relative to the background rect's true center regardless of pivot.
/// </summary>
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;
    [SerializeField] private float handleRange = 75f;
    [SerializeField] private float deadZone = 0.1f;

    public Vector2 Direction { get; private set; }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (background == null || handle == null) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out Vector2 localPos))
        {
            // Offset by rect.center so dragging left/down produces negative X/Y regardless of RectTransform pivot
            Vector2 centered = localPos - background.rect.center;
            Vector2 raw = Vector2.ClampMagnitude(centered / handleRange, 1f);

            Direction = raw.magnitude < deadZone ? Vector2.zero : raw;
            handle.anchoredPosition = raw * handleRange;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Direction = Vector2.zero;
        if (handle != null) handle.anchoredPosition = Vector2.zero;
    }

    private void OnDisable()
    {
        Direction = Vector2.zero;
        if (handle != null) handle.anchoredPosition = Vector2.zero;
    }
}
