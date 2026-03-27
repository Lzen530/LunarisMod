using LunarisMod.LunarisModCode.Cards;
using LunarisMod.LunarisModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class PhaseShift : LunarisModCard
{
    public PhaseShift() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get => new[] { CardKeyword.Retain };
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int current = base.Owner.Creature.GetPowerAmount<MoonPhasePower>();
        if (current == 0) current = 1;

        int next = (current % 3) + 1;

        if (base.Owner.Creature.HasPower<MoonPhasePower>())
        {
            var existing = base.Owner.Creature.GetPower<MoonPhasePower>();
            await PowerCmd.Remove(existing);
        }

        await PowerCmd.Apply<MoonPhasePower>(base.Owner.Creature, next, base.Owner.Creature, this, false);

        if (base.Owner.Creature.HasPower<PhaseShiftedThisTurnPower>())
        {
            var prev = base.Owner.Creature.GetPower<PhaseShiftedThisTurnPower>();
            if (prev != null)
                await PowerCmd.Remove(prev);
        }

        await PowerCmd.Apply<PhaseShiftedThisTurnPower>(base.Owner.Creature, 1, base.Owner.Creature, this, false);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}