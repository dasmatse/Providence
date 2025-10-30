using System.Collections.Generic;
using UnityEngine;

public class CardEngine
{
    public struct StepLog { public string description; }

    public static (int finalValue, List<StepLog> log) ApplyEffects(DiceModel dice, List<DraggableCard> cards)
    {
        int value = dice.value;
        var log = new List<StepLog>();

        Debug.Log($"[Engine] START die: type={dice.type}, value={dice.value}, cards={cards.Count}");

        foreach (var card in cards)
        {
            var so = card.cardTemplate;
            if (so == null)
            {
                Debug.Log($"[Engine] SKIP card '{card.name}': SO=null");
                continue;
            }

            if (so.effects == null || so.effects.Length == 0)
            {
                Debug.Log($"[Engine] SKIP card '{so.displayName}': no effects");
                continue;
            }

            Debug.Log($"[Engine] CARD '{so.displayName}': effects={so.effects.Length}");

            foreach (var eff in so.effects)
            {
                // 1) Условие (null => Any)
                bool condOk = (eff.condition == null) || CheckCondition(eff, dice, value);
                if (!condOk)
                {
                    Debug.Log($"[Engine]  - cond FAIL: {DescribeCondition(eff)} (dieType={dice.type}, curVal={value})");
                    continue;
                }

                // 2) Вероятность (если поле есть)
                float p = Mathf.Clamp01(eff.probability <= 0f ? 1f : eff.probability); // по умолчанию 1
                float r = Random.value;
                if (r > p)
                {
                    Debug.Log($"[Engine]  - roll FAIL: r={r:F2} > p={p:F2}");
                    continue;
                }

                // 3) Операция
                switch (eff.operation)
                {
                    case EffectOperation.AddValue:
                        value += eff.intParam;
                        dice.log.Add($"{so.displayName}: +{eff.intParam} → {value}");
                        Debug.Log($"[Engine]  - ADD {eff.intParam} => {value}");
                        break;

                    case EffectOperation.MultiplyValue:
                        value = Mathf.RoundToInt(value * (eff.floatParam == 0f ? 1f : eff.floatParam));
                        dice.log.Add($"{so.displayName}: ×{eff.floatParam} → {value}");
                        Debug.Log($"[Engine]  - MUL {eff.floatParam} => {value}");
                        break;

                    case EffectOperation.SetToValue:
                        value = eff.intParam;
                        dice.log.Add($"{so.displayName}: set = {value}");
                        Debug.Log($"[Engine]  - SET {value}");
                        break;

                    case EffectOperation.ChangeType:
                        dice.type = eff.setTypeTo;
                        dice.log.Add($"{so.displayName}: type → {dice.type}");
                        Debug.Log($"[Engine]  - TYPE => {dice.type}");
                        break;
                }
            }
        }

        dice.value = value;
        Debug.Log($"[Engine] END die => {value}");
        return (value, log);
    }

    // NB: условия сравниваем с ТЕКУЩИМ value (а не исходным dice.value)
    private static bool CheckCondition(EffectEntry eff, DiceModel dice, int currentValue)
    {
        switch (eff.condition.kind)
        {
            case ConditionKind.Any:          return true;
            case ConditionKind.TypeIs:       return dice.type == eff.condition.type;
            case ConditionKind.ValueAtLeast: return currentValue >= eff.condition.threshold;
            case ConditionKind.ValueAtMost:  return currentValue <= eff.condition.threshold;
            default: return true;
        }
    }

    private static string DescribeCondition(EffectEntry eff)
    {
        if (eff.condition == null) return "Any(null)";
        switch (eff.condition.kind)
        {
            case ConditionKind.Any:          return "Any";
            case ConditionKind.TypeIs:       return $"TypeIs({eff.condition.type})";
            case ConditionKind.ValueAtLeast: return $"Value>= {eff.condition.threshold}";
            case ConditionKind.ValueAtMost:  return $"Value<= {eff.condition.threshold}";
            default: return "Unknown";
        }
    }

    public static (int finalValue, List<StepLog> log) TraverseGraph(DiceModel dice, DraggableCard start)
    {   
    var visited = new HashSet<DraggableCard>();
    var log = new List<StepLog>();
    int value = dice.value;

    void Walk(DraggableCard card)
    {
        if (card == null || visited.Contains(card)) return;
        visited.Add(card);

        var so = card.cardTemplate;
        if (so != null)
        {
            foreach (var eff in so.effects)
            {
                if (!CheckCondition(eff, dice, value)) continue;
                if (eff.operation == EffectOperation.AddValue)
                    value += eff.intParam;
                if (eff.operation == EffectOperation.MultiplyValue)
                    value = Mathf.RoundToInt(value * eff.floatParam);
                log.Add(new StepLog { description = $"{so.displayName}: {eff.operation} → {value}" });
            }
        }

        foreach (var next in LinkManager.Instance.GetNext(card))
            Walk(next);
    }

    Walk(start);
    dice.value = value;
    return (value, log);
    }

}
