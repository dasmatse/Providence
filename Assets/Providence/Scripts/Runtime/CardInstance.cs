using System.Collections.Generic;

[System.Serializable]
public class CardInstance
{
    // Ссылка на шаблон карты (ScriptableObject)
    public CardSO template;

    // Позиция карты на столе (0, 1, 2...)
    public int slotIndex = -1;

    // Карты, подложенные под эту (для будущих комбинаций)
    public List<CardInstance> modifiers = new List<CardInstance>();

    // Флаг — использовалась ли карта в этом раунде
    public bool usedThisRound = false;
}

