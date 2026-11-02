using System.Text;

// 회복 효과를 화면 문장으로 만든다. 머리 위 글자("+12 배고픔")와 가방 설명("열매 — 배고픔 +12")이 같은 이름을 쓰게 모았다.
public static class ItemEffectText
{
    public static string StatName(StatType type)
    {
        switch (type)
        {
            case StatType.Hunger: return "배고픔";
            case StatType.Thirst: return "갈증";
            case StatType.Temperature: return "체온";
            default: return "체력";
        }
    }

    // 머리 위 글자: "+10 배고픔 +20 갈증"
    public static string Gain(ItemData item)
    {
        var builder = new StringBuilder();
        AppendGain(builder, StatType.Hunger, item.HungerRestore);
        AppendGain(builder, StatType.Thirst, item.ThirstRestore);
        AppendGain(builder, StatType.Health, item.HealthRestore);
        return builder.ToString();
    }

    public static string Gain(StatType type, float amount)
    {
        var builder = new StringBuilder();
        AppendGain(builder, type, amount);
        return builder.ToString();
    }

    // 가방 설명: "코코넛 — 배고픔 +10, 갈증 +20"
    public static string Describe(ItemData item)
    {
        var builder = new StringBuilder(item.DisplayName).Append(" — ");
        int start = builder.Length;
        AppendEffect(builder, start, StatType.Hunger, item.HungerRestore);
        AppendEffect(builder, start, StatType.Thirst, item.ThirstRestore);
        AppendEffect(builder, start, StatType.Health, item.HealthRestore);
        return builder.ToString();
    }

    private static void AppendGain(StringBuilder builder, StatType type, float amount)
    {
        if (amount <= 0f)
        {
            return;
        }
        if (builder.Length > 0)
        {
            builder.Append(' ');
        }
        builder.Append('+').Append(amount.ToString("0.#")).Append(' ').Append(StatName(type));
    }

    private static void AppendEffect(StringBuilder builder, int start, StatType type, float amount)
    {
        if (amount <= 0f)
        {
            return;
        }
        if (builder.Length > start)
        {
            builder.Append(", ");
        }
        builder.Append(StatName(type)).Append(" +").Append(amount.ToString("0.#"));
    }
}
