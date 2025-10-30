using System.Collections.Generic;
using UnityEngine;
using TMPro; // TextMeshPro
using System.Linq;

public class InterrogationManager : MonoBehaviour
{
    [Header("Цели/параметры")]
    public int targetCap = 100;
    public int diceCount = 4;

    [Header("UI")]
    public TextMeshProUGUI resultText;      // выводим итог
    public Transform diceContainer;         // куда рисовать UI-кубики (просто визуал)
    public TextMeshProUGUI logText;         // текстовый лог шагов (опционально)

    [Header("Стартовая рука")]
    public Transform handPanel;             // куда спавним карты в руку
    public GameObject cardPrefab;           // префаб одной карты (CardPrefab)
    public List<CardSO> startingCards;      // список стартовых SO

    [Header("Dice UI")]
    public GameObject diceUIPrefab;         // префаб отображения кубика
    public Transform diceUIPanel;           // (если используешь отдельную панель под кубики)

    [Header("Доска")]
    public BoardArea board;                 // ссылка на зону доски (назначь в инспекторе)

    private void Start()
    {
        if (board == null) board = FindObjectOfType<BoardArea>();
        SpawnStartingCards();
    }

    // Возвращает упорядоченную цепочку карт, начиная с entryCard, обход в глубину без повторов.
private List<DraggableCard> BuildChainFromGraph(DraggableCard entry)
{
    var result = new List<DraggableCard>();
    var visited = new HashSet<DraggableCard>();

    void DFS(DraggableCard node)
    {
        if (!node || visited.Contains(node)) return;
        visited.Add(node);
        result.Add(node);

        // берём все исходящие; пока — в порядке добавления
        var next = LinkManager.Instance ? LinkManager.Instance.GetNext(node) : null;
        if (next != null)
            foreach (var n in next) DFS(n);
    }

    DFS(entry);
    return result;
}

// Применяет граф к кубику: запускает с каждой входной карты по цепочке
private int ApplyGraphToDie(DiceModel die, Transform boardRoot)
{
    int value = die.value;

    var entries = LinkManager.Instance
        ? LinkManager.Instance.GetEntryCards(boardRoot)
        : new List<DraggableCard>();

    // Если нет входных — используем все карты как линейку слева-направо (fallback)
    if (entries.Count == 0)
    {
        var linear = new List<DraggableCard>();
        foreach (Transform child in boardRoot)
        {
            var c = child.GetComponent<DraggableCard>();
            if (c) linear.Add(c);
        }

        var (finalLinear, _) = CardEngine.ApplyEffects(die, linear);
        return finalLinear;
    }

    // Иначе — запускаем по каждой входной ветке (для простоты суммируем вклад; 
    // можно по дизайну брать max/last/aggregate по-другому)
    int acc = 0;
    foreach (var start in entries)
    {
        var chain = BuildChainFromGraph(start);
        var (fv, _) = CardEngine.ApplyEffects(die, chain);
        acc += fv;
    }

    return acc;
}

    public void RollDice()
    {
        // очистить UI-лог
        if (logText != null) logText.text = "";

        // 1) Сгенерировать кубики
        var dice = new DiceModel[diceCount];
        for (int i = 0; i < diceCount; i++)
        {
            dice[i] = new DiceModel
            {
                type  = (DiceType)Random.Range(0, 5), // Fear..Neutral
                value = Random.Range(1, 7)
            };
        }

        // 2) Собрать выложенные на доску карты (в порядке их расположения)
        var boardCards = GetCardsOnBoard();

        Debug.Log($"[Roll] Cards on board: {boardCards.Count}");
        for (int i = 0; i < boardCards.Count; i++)
        {
        var c = boardCards[i];
        var so = c.cardTemplate;
        Debug.Log($"[Roll] Card {i}: go={c.name}, so={(so ? so.displayName : "NULL")}, effects={(so && so.effects != null ? so.effects.Length : -1)}");
        }

        // 3) Прогнать каждый кубик через CardEngine
        int totalPoints = 0;
        foreach (var die in dice)
        {
        // прогон по графу
        int finalValue = ApplyGraphToDie(die, board.boardRect);
        totalPoints += finalValue;

        if (logText != null)
            logText.text += $"<b>🎲 {die.type}: {die.value} → {finalValue}</b>\n";
        }

        // 4) Итог в UI
        if (resultText != null)
            resultText.text = $"Result: {totalPoints}/{targetCap}";

        // 5) Обновить визуальные кубики (если используешь diceContainer)
        if (diceContainer != null && diceUIPrefab != null)
        {
            foreach (Transform child in diceContainer) Destroy(child.gameObject);
            foreach (var d in dice)
            {
                var ui = Instantiate(diceUIPrefab, diceContainer);
                var view = ui.GetComponent<DiceUI>();
                if (view != null) view.SetValue(d.value); // простой вывод числа
            }
        }
    }

    /// <summary>
    /// Возвращает список DraggableCard, выложенных на доску (порядок — по иерархии).
    /// </summary>
    private List<DraggableCard> GetCardsOnBoard()
    {
        var list = new List<DraggableCard>();
        if (board == null || board.boardRect == null) return list;

        foreach (Transform child in board.boardRect)
        {
            var card = child.GetComponent<DraggableCard>();
            if (card != null && card.cardTemplate != null)
                list.Add(card);
        }

        // при желании можно сортировать по X, чтобы имитировать «слева-направо»
        list = list.OrderBy(c => (c.transform as RectTransform)?.anchoredPosition.x ?? 0f).ToList();

        return list;
    }

    private void SpawnStartingCards()
    {
        if (handPanel == null || cardPrefab == null || startingCards == null) return;

        foreach (var cardData in startingCards)
        {
            var go = Instantiate(cardPrefab, handPanel);
            go.name = cardData.displayName;

            var draggable = go.GetComponent<DraggableCard>();
            if (draggable != null)
            {
                // назначаем шаблон
                draggable.cardTemplate = cardData;

                // если используешь runtime-состояние карты
                draggable.instance = new CardInstance
                {
                    template = cardData,
                    slotIndex = -1
                };

                // если в префабе есть TMP-текст — обновим заголовок
                var text = go.GetComponentInChildren<TextMeshProUGUI>();
                if (text != null) text.text = cardData.displayName;

                // укажем доску (чтобы DraggableCard не искал её)
                if (draggable.board == null && board != null)
                    draggable.board = board;
            }
        }
    }
}
