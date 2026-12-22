using UnityEngine;
using UnityEngine.EventSystems;

public class CameraTouchArea : MonoBehaviour, IDragHandler
{
    public MobilePlayerController playerController;
    public float dragMultiplier = 1f;

    public void OnDrag(PointerEventData eventData)
    {
        if (playerController == null)
            return;

        playerController.AddCameraInput(eventData.delta * dragMultiplier);
    }
}