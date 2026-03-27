using MegaCrit.Sts2.Core.Models;
using System;
using System.Reflection;

namespace LunarisMod.LunarisModCode;

/// <summary>
/// CardEnergyCost의 공개 API가 모호할 때 플레이 비용(정수)을 읽습니다. BaseValue/Value 등 런타임 프로퍼티를 순서대로 시도합니다.
/// </summary>
internal static class CardEnergyCostReader
{
    private static readonly string[] PropertyNames = ["BaseValue", "Value", "Amount", "Cost", "Energy", "IntValue"];

    internal static int GetPlayCost(CardModel card)
    {
        if (card.EnergyCost == null)
            return 0;

        object ec = card.EnergyCost;
        var t = ec.GetType();
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        foreach (var name in PropertyNames)
        {
            var p = t.GetProperty(name, flags);
            if (p == null)
                continue;

            var v = p.GetValue(ec);
            int? n = ConvertToNonNegativeInt(v);
            if (n.HasValue)
                return n.Value;
        }

        return 0;
    }

    private static int? ConvertToNonNegativeInt(object? v)
    {
        if (v == null)
            return null;

        return v switch
        {
            int i => Math.Max(0, i),
            uint ui => (int)Math.Min(ui, int.MaxValue),
            long l => l >= 0 ? (int)Math.Min(l, int.MaxValue) : 0,
            decimal d => Math.Max(0, (int)d),
            float f => Math.Max(0, (int)f),
            double dbl => Math.Max(0, (int)dbl),
            _ => null
        };
    }
}
