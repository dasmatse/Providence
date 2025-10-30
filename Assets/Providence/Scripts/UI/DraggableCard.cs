using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableCard : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerClickHandler
{
    private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private Vector2 grabOffset;

    [Header("Refs")]
    public CardSO cardTemplate;
    public CardInstance instance;
    public BoardArea board;

    private static DraggableCard linkingFrom; // первая карта при линковке

    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        rectTransform = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (!canvasGroup) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        if (!board) board = FindObjectOfType<BoardArea>();
    }

    // ---------- ПКМ: соединение карт ----------
    public void OnPointerClick(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Right) return;

        if (linkingFrom == null)
        {
            linkingFrom = this;
            // (опц.) подсветка: transform.localScale = Vector3.one * 1.05f;
            Debug.Log($"[Link] Start: {name}");
        }
        else
        {
            if (LinkManager.Instance && linkingFrom != this)
            {
                if (LinkManager.Instance.AddLink(linkingFrom, this))
                    Debug.Log($"[Link] {linkingFrom.name} → {name}");
            }
            // (опц.) снять подсветку: linkingFrom.transform.localScale = Vector3.one;
            linkingFrom = null;
        }
    }

    // ---------- ЛКМ: перетаскивание ----------
    public void OnBeginDrag(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left) return;

        originalParent = transform.parent;
        grabOffset = (Vector2)transform.position - e.position; // экранное смещение
        transform.SetParent(canvas.transform, true);
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left) return;
        transform.position = e.position + grabOffset;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left) return;

        canvasGroup.blocksRaycasts = true;

        if (!board) { ReturnToHand(); return; }

        if (board.IsInEntryZone(e.position))
        {
            transform.SetParent(board.boardRect, false);
            transform.SetAsLastSibling();
            transform.position = e.position;
            Debug.Log($"[Drop] {name} on board");
        }
        else
        {
            ReturnToHand();
        }
    }

    private void ReturnToHand()
    {
        transform.SetParent(originalParent, false);
        rectTransform.anchoredPosition = Vector2.zero;
    }
}
