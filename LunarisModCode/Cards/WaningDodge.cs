using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class WaningDodge : LunarisModCard
{
    public WaningDodge() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar("CrescentBlock", 6m, ValueProp.Move),
        new CardsVar("CrescentDraw", 1),
        new BlockVar("HalfBlock", 9m, ValueProp.Move),
        new EnergyVar("HalfEnergyNext", 1),
        new BlockVar("FullBlock", 12m, ValueProp.Move),
        new EnergyVar("FullEnergyNext", 1)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        if (IsCrescent)
        {
            await CreatureCmd.GainBlock(base.Owner.Creature, (BlockVar)base.DynamicVars["CrescentBlock"], cardPlay, false);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["CrescentDraw"].IntValue, base.Owner, false);
        }
        else if (IsFull)
        {
            await CreatureCmd.GainBlock(base.Owner.Creature, (BlockVar)base.DynamicVars["FullBlock"], cardPlay, false);
            await PowerCmd.Apply<EnergyNextTurnPower>(base.Owner.Creature, base.DynamicVars["FullEnergyNext"].IntValue, base.Owner.Creature, this, false);
        }
        else
        {
            await CreatureCmd.GainBlock(base.Owner.Creature, (BlockVar)base.DynamicVars["HalfBlock"], cardPlay, false);
            await PowerCmd.Apply<EnergyNextTurnPower>(base.Owner.Creature, base.DynamicVars["HalfEnergyNext"].IntValue, base.Owner.Creature, this, false);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["CrescentBlock"].UpgradeValueBy(3m);
        base.DynamicVars["HalfBlock"].UpgradeValueBy(3m);
        base.DynamicVars["FullBlock"].UpgradeValueBy(3m);
    }
}
