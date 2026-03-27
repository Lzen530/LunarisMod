using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class MoonriseSurge : LunarisModCard
{
    public MoonriseSurge() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar("Energy", 1),
        new CardsVar("StarfallCount", 2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        base.Owner.PlayerCombatState?.GainEnergy(base.DynamicVars["Energy"].IntValue);

        int n = base.DynamicVars["StarfallCount"].IntValue;
        for (int i = 0; i < n; i++)
            await CardPileCmd.Add(ModelDb.Card<Starfall>(), PileType.Draw, CardPilePosition.Random, null, false);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
        base.DynamicVars["StarfallCount"].UpgradeValueBy(1m);
    }
}
