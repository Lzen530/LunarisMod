using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class StarlitPact : LunarisModCard
{
    public StarlitPact() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar("CrescentEnergy", 1),
        new CardsVar("CrescentDraw", 2),
        new EnergyVar("HalfEnergy", 1),
        new CardsVar("HalfDraw", 2),
        new EnergyVar("FullEnergy", 2),
        new CardsVar("FullDraw", 3)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        if (IsCrescent)
        {
            base.Owner.PlayerCombatState?.GainEnergy(base.DynamicVars["CrescentEnergy"].IntValue);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["CrescentDraw"].IntValue, base.Owner, false);
        }
        else if (IsFull)
        {
            base.Owner.PlayerCombatState?.GainEnergy(base.DynamicVars["FullEnergy"].IntValue);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["FullDraw"].IntValue, base.Owner, false);
        }
        else
        {
            base.Owner.PlayerCombatState?.GainEnergy(base.DynamicVars["HalfEnergy"].IntValue);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["HalfDraw"].IntValue, base.Owner, false);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["CrescentDraw"].UpgradeValueBy(1m);
        base.DynamicVars["HalfDraw"].UpgradeValueBy(1m);
        base.DynamicVars["FullDraw"].UpgradeValueBy(1m);
    }
}
