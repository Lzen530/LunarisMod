using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;

namespace LunarisMod.LunarisModCode.Cards;

/// <summary>
/// 단일 위상용 DamageVar. 생성자 편의를 위한 thin wrapper.
/// Strength 적용은 base game 훅(ValueProp.Move → IsPoweredAttack)이 담당.
/// </summary>
public class DamageVar : MegaCrit.Sts2.Core.Localization.DynamicVars.DamageVar
{
    public DamageVar(string name, decimal damage, ValueProp props) : base(name, damage, props) { }
    public DamageVar(decimal damage, ValueProp props) : base(damage, props) { }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);
        Godot.GD.Print($"[Lunaris] DamageVar card={card.GetType().Name} name={Name} runGlobalHooks={runGlobalHooks} BaseValue={BaseValue} PreviewValue={PreviewValue}");
    }
}

/// <summary>
/// 위상별로 다른 피해 기반 값을 갖는 DamageVar.
/// UpdateCardPreview에서 현재 위상 기반 값을 골라 적용하고,
/// Strength 계산은 base game 훅에 위임한다.
/// </summary>
public class PhaseDamageVar : DamageVar
{
    private decimal _crescent;
    private decimal _half;
    private decimal _full;

    private decimal _crescentBonus;
    private decimal _halfBonus;
    private decimal _fullBonus;

    public decimal CrescentValue => _crescent + _crescentBonus;
    public decimal HalfValue     => _half     + _halfBonus;
    public decimal FullValue     => _full     + _fullBonus;

    public PhaseDamageVar(string name, decimal crescent, decimal half, decimal full, ValueProp props)
        : base(name, Math.Max(0m, crescent), props)
    {
        _crescent = crescent;
        _half     = half;
        _full     = full;
    }

    public void UpgradeCrescentBy(decimal amount) { _crescentBonus += amount; }
    public void UpgradeHalfBy(decimal amount)     { _halfBonus     += amount; }
    public void UpgradeFullBy(decimal amount)     { _fullBonus     += amount; }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);

        Godot.GD.Print($"[Lunaris] PhaseDamageVar card={card.GetType().Name} runGlobalHooks={runGlobalHooks} BaseValue={BaseValue} PreviewValue_after_base={PreviewValue}");

        if (card is LunarisModCard lc && lc.Owner?.Creature != null)
        {
            int phase = lc.CurrentPhase;
            decimal phaseBase = lc.IsCrescent ? CrescentValue
                              : lc.IsFull     ? FullValue
                              : lc.IsHalf     ? HalfValue
                              :                 BaseValue;

            decimal strengthMod = PreviewValue - BaseValue;
            PreviewValue = phaseBase < 0m ? 0m : phaseBase + strengthMod;

            Godot.GD.Print($"[Lunaris] PhaseDamageVar phase={phase} phaseBase={phaseBase} strengthMod={strengthMod} PreviewValue_final={PreviewValue}");
        }
        else
        {
            Godot.GD.Print($"[Lunaris] PhaseDamageVar Owner={card.Owner?.GetType().Name ?? "null"} skipped phase adjustment");
        }
    }
}

/// <summary>
/// 카드 설명용 위상별 피해 플레이스홀더(CrescentDamage, HalfDamage, FullDamage).
/// <see cref="PhaseDamageVar"/>와 같은 수치로 두고, 강화 시 <see cref="PhaseDamageVar"/>와 같은 델타만큼 함께 올립니다.
/// </summary>
public static class PhaseDamageRowLabels
{
    public static IEnumerable<DynamicVar> Create(decimal crescent, decimal half, decimal full, ValueProp props) =>
    [
        new DamageVar("CrescentDamage", crescent, props),
        new DamageVar("HalfDamage", half, props),
        new DamageVar("FullDamage", full, props)
    ];

    public static void UpgradeCrescent(LunarisModCard card, decimal amt) =>
        card.DynamicVars["CrescentDamage"].UpgradeValueBy(amt);

    public static void UpgradeHalf(LunarisModCard card, decimal amt) =>
        card.DynamicVars["HalfDamage"].UpgradeValueBy(amt);

    public static void UpgradeFull(LunarisModCard card, decimal amt) =>
        card.DynamicVars["FullDamage"].UpgradeValueBy(amt);
}
