using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LunarisMod.LunarisModCode.Cards;

/// <summary>
/// 단일 위상용 BlockVar. 생성자 편의를 위한 thin wrapper.
/// Dexterity 적용은 base game 훅(ValueProp.Move → IsPoweredCardOrMonsterMoveBlock)이 담당.
/// </summary>
public class BlockVar : MegaCrit.Sts2.Core.Localization.DynamicVars.BlockVar
{
    public BlockVar(string name, decimal block, ValueProp props) : base(name, block, props) { }
    public BlockVar(decimal block, ValueProp props) : base(block, props) { }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);
        Godot.GD.Print($"[Lunaris] BlockVar card={card.GetType().Name} name={Name} runGlobalHooks={runGlobalHooks} BaseValue={BaseValue} PreviewValue={PreviewValue}");
    }
}

/// <summary>
/// 위상별로 다른 방어도 기반 값을 갖는 BlockVar.
/// UpdateCardPreview에서 현재 위상 기반 값을 골라 적용하고,
/// Dexterity 계산은 base game 훅에 위임한다.
/// </summary>
public class PhaseBlockVar : BlockVar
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

    public PhaseBlockVar(string name, decimal crescent, decimal half, decimal full, ValueProp props)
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

        Godot.GD.Print($"[Lunaris] PhaseBlockVar card={card.GetType().Name} runGlobalHooks={runGlobalHooks} BaseValue={BaseValue} PreviewValue_after_base={PreviewValue}");

        if (card is LunarisModCard lc && lc.Owner?.Creature != null)
        {
            int phase = lc.CurrentPhase;
            decimal phaseBase = lc.IsCrescent ? CrescentValue
                              : lc.IsFull     ? FullValue
                              : lc.IsHalf     ? HalfValue
                              :                 BaseValue;

            decimal dexMod = PreviewValue - BaseValue;
            PreviewValue = phaseBase < 0m ? 0m : phaseBase + dexMod;

            Godot.GD.Print($"[Lunaris] PhaseBlockVar phase={phase} phaseBase={phaseBase} dexMod={dexMod} PreviewValue_final={PreviewValue}");
        }
        else
        {
            Godot.GD.Print($"[Lunaris] PhaseBlockVar Owner={card.Owner?.GetType().Name ?? "null"} skipped phase adjustment");
        }
    }
}
