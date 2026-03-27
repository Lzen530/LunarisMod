using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class LunarDraft : LunarisModCard
{
    public LunarDraft() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar("CrescentDraw", 1),
        new CardsVar("HalfDraw", 1),
        new BlockVar("HalfBlock", 7m, ValueProp.Move),
        new EnergyVar("FullEnergy", 1),
        new CardsVar("FullDraw", 2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        if (IsCrescent)
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["CrescentDraw"].IntValue, base.Owner, false);
        else if (IsFull)
        {
            base.Owner.PlayerCombatState?.GainEnergy(base.DynamicVars["FullEnergy"].IntValue);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["FullDraw"].IntValue, base.Owner, false);
        }
        else
        {
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["HalfDraw"].IntValue, base.Owner, false);
            await CreatureCmd.GainBlock(base.Owner.Creature, (BlockVar)base.DynamicVars["HalfBlock"], cardPlay, false);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["CrescentDraw"].UpgradeValueBy(1m);
        base.DynamicVars["HalfDraw"].UpgradeValueBy(1m);
        base.DynamicVars["FullDraw"].UpgradeValueBy(1m);
        base.DynamicVars["HalfBlock"].UpgradeValueBy(3m);
    }
}
