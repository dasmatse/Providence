using UnityEngine;

[CreateAssetMenu(menuName = "Providence/Card")]
public class CardSO : ScriptableObject
{
    public string cardId;
    public string displayName;
    [TextArea] public string description;
    public Sprite icon;

    public EffectEntry[] effects; //эффекты карты
    public int maxOutgoing = 2; //максимальное количество исходящих ссылок
}

[System.Serializable]
public class EffectEntry
{
    public Condition condition;      // когда срабатывает эффект
    public EffectOperation operation;// что делает эффект
    [Range(0f,1f)] public float probability = 1f; // вероятность успеха (может быть изменена персонажем)
    public int intParam;     // например +3 или множитель
    public float floatParam; // или процентные множители если нужно
    public DiceType setTypeTo; // используется для операции ChangeType
}

public enum ConditionKind { Any, TypeIs, ValueAtLeast, ValueAtMost } //любой, тип равен, значение больше, значение меньше
[System.Serializable]
public class Condition
{
    public ConditionKind kind = ConditionKind.Any;
    public DiceType type; // для TypeIs
    public int threshold; // для проверки значений
}

public enum EffectOperation { AddValue, MultiplyValue, SetToValue, ChangeType, TagAsEmotion } //добавить значение, умножить значение, установить значение, изменить тип, пометить как эмоцию
