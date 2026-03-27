using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class SurgeTide : LunarisModCard
{
    public SurgeTide() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar("Draw", 4)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        var pcs = base.Owner.PlayerCombatState;
        if (pcs != null)
        {
            foreach (var c in pcs.Hand.Cards.ToList())
            {
                if (c != this)
                    await CardPileCmd.Add(c, PileType.Discard, CardPilePosition.Top, null, false);
            }
        }

        await CardPileCmd.Draw(choiceContext, base.DynamicVars["Draw"].IntValue, base.Owner, false);
    }

    protected override void OnUpgrade() => base.EnergyCost.UpgradeBy(-1);
}
