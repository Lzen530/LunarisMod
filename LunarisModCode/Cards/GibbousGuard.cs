using LunarisMod.LunarisModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class GibbousGuard : LunarisModCard
{
    public GibbousGuard() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar("Block", 6m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        var bv = (BlockVar)base.DynamicVars["Block"];
        await CreatureCmd.GainBlock(base.Owner.Creature, bv, cardPlay, false);

        if (base.Owner.Creature.HasPower<PhaseShiftedThisTurnPower>())
        {
            await CreatureCmd.GainBlock(base.Owner.Creature, bv, cardPlay, false);
            await CreatureCmd.GainBlock(base.Owner.Creature, bv, cardPlay, false);
        }
    }

    protected override void OnUpgrade() => base.DynamicVars["Block"].UpgradeValueBy(1m);
}
