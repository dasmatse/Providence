using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class CardSlot : MonoBehaviour, IDropHandler
{
    public int slotIndex;
    public TextMeshProUGUI slotText; // ссылка на TMP текст
    public Image slotImage;           // фон слота

    private DraggableCard currentCard; // кто сейчас лежит в слоте

    private Color defaultColor;
    public Color occupiedColor = new Color(0.3f, 0.6f, 0.9f, 0.4f);

    void Awake()
    {
        if (slotImage == null)
            slotImage = GetComponent<Image>();
        if (slotText == null)
            slotText = GetComponentInChildren<TextMeshProUGUI>();

        if (slotImage != null)
            defaultColor = slotImage.color;
    }

    public void OnDrop(PointerEventData eventData)
    {
        var card = eventData.pointerDrag?.GetComponent<DraggableCard>();
        if (card == null) return;

        // визуально перемещаем карту
        card.transform.SetParent(transform);
        card.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        // логика менеджера
        var manager = FindObjectOfType<InterrogationManager>();
        if (manager == null) return;

        if (card.instance == null)
        {
            Debug.LogWarning("Карта не имеет instance");
            return;
        }

        // обновляем индекс и добавляем
        card.instance.slotIndex = slotIndex;

        // сохраняем текущую карту в слоте
        currentCard = card;

        // визуальный апдейт
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (currentCard != null && currentCard.instance?.template != null)
        {
            slotText.text = currentCard.instance.template.displayName;
            if (slotImage != null)
                slotImage.color = occupiedColor;
        }
        else
        {
            slotText.text = "Empty Slot";
            if (slotImage != null)
                slotImage.color = defaultColor;
        }
    }

    public void ClearSlot()
    {
        currentCard = null;
        UpdateVisual();
    }
}
