using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform background;
    public RectTransform handle;

    public float Horizontal { get; private set; }
    public float Vertical { get; private set; }

    private Vector2 input;

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (background == null || handle == null)
            return;

        Vector2 localPoint;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out localPoint
        );

        float radiusX = background.sizeDelta.x / 2f;
        float radiusY = background.sizeDelta.y / 2f;

        input = new Vector2(localPoint.x / radiusX, localPoint.y / radiusY);
        input = Vector2.ClampMagnitude(input, 1f);

        Horizontal = input.x;
        Vertical = input.y;

        handle.anchoredPosition = new Vector2(input.x * radiusX, input.y * radiusY);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        input = Vector2.zero;
        Horizontal = 0f;
        Vertical = 0f;

        if (handle != null)
            handle.anchoredPosition = Vector2.zero;
    }
}
