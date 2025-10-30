using UnityEngine;
using UnityEngine.EventSystems;

public class BoardArea : MonoBehaviour, IDropHandler
{
    public RectTransform boardRect;

    private void Awake()
    {
        if (boardRect == null)
            boardRect = GetComponent<RectTransform>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        // Сюда не нужно ничего писать — логика уже в DraggableCard
    }

    public bool IsInEntryZone(Vector2 screenPosition)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(boardRect, screenPosition);
    }
}
