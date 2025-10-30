using System.Collections.Generic;
using UnityEngine;

public class CardNode : MonoBehaviour
{
    public CardSO template;
    public List<CardNode> nextNodes = new List<CardNode>(); // outgoing logical links
    public int nodeId; // optional id for debugging

    // UI parts
    public TMPro.TextMeshProUGUI titleText;
    public Transform anchorOut; // anchor for outgoing connections

    public void Init(CardSO so)
    {
        template = so;
        if (titleText) titleText.text = so.displayName;
    }

    // Apply effects from template to die. Returns whether die should continue (true) and optionally modification applied.
    public void ApplyEffects(DiceModel die, SuspectSO suspect)
    {
        if (template == null) return;
        foreach (var eff in template.effects)
        {
            // check condition
            if (!CheckCondition(eff, die)) continue;

            // probability: base * suspect modifier (example: if effect targets Fear, scale by suspect.fearBias)
            float prob = eff.probability;
            prob *= AdjustProbabilityBySuspect(eff, suspect);

            if (UnityEngine.Random.value > prob)
            {
                die.log.Add($"[{template.displayName}] effect failed (prob {prob:F2})");
                continue;
            }

            // apply operation
            switch (eff.operation)
            {
                case EffectOperation.AddValue:
                    die.value += eff.intParam;
                    die.log.Add($"{template.displayName}: +{eff.intParam} => {die.value}");
                    break;
                case EffectOperation.MultiplyValue:
                    die.value = Mathf.Max(1, Mathf.RoundToInt(die.value * eff.floatParam));
                    die.log.Add($"{template.displayName}: *{eff.floatParam} => {die.value}");
                    break;
                case EffectOperation.SetToValue:
                    die.value = eff.intParam;
                    die.log.Add($"{template.displayName}: set {die.value}");
                    break;
                case EffectOperation.ChangeType:
                    die.type = eff.setTypeTo;
                    die.log.Add($"{template.displayName}: type -> {die.type}");
                    break;
                case EffectOperation.TagAsEmotion:
                    die.log.Add($"{template.displayName}: tag {eff.setTypeTo}");
                    die.type = eff.setTypeTo;
                    break;
            }
        }
    }

    private bool CheckCondition(EffectEntry eff, DiceModel die)
    {
        switch (eff.condition.kind)
        {
            case ConditionKind.Any: return true;
            case ConditionKind.TypeIs: return die.type == eff.condition.type;
            case ConditionKind.ValueAtLeast: return die.value >= eff.condition.threshold;
            case ConditionKind.ValueAtMost: return die.value <= eff.condition.threshold;
            default: return true;
        }
    }

    private float AdjustProbabilityBySuspect(EffectEntry eff, SuspectSO suspect)
    {
        // simple rule: if effect targets Fear, scale with suspect.fearBias etc.
        if (suspect == null) return 1f;
        if (eff.operation == EffectOperation.ChangeType || eff.operation == EffectOperation.TagAsEmotion)
        {
            if (eff.setTypeTo == DiceType.Fear) return suspect.fearBias;
            if (eff.setTypeTo == DiceType.Anger) return suspect.angerBias;
            if (eff.setTypeTo == DiceType.Doubt) return suspect.doubtBias;
            if (eff.setTypeTo == DiceType.Euphoria) return suspect.euphoriaBias;
        }
        // default neutral scaling
        return 1f;
    }
}
