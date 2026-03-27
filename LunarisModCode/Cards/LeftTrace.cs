using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class LeftTrace : LunarisModCard
{
    public LeftTrace() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PhaseDamageVar("Damage", 5m, 6m, 2m, ValueProp.Move),
        ..PhaseDamageRowLabels.Create(5m, 6m, 2m, ValueProp.Move),
        new CardsVar("Draw", 1),
        new PowerVar<VulnerablePower>("Vulnerable", 1m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
        var dmg = (PhaseDamageVar)base.DynamicVars["Damage"];

        if (IsCrescent)
        {
            await DamageCmd.Attack(dmg.CrescentValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await PowerCmd.Apply<VulnerablePower>(cardPlay.Target, base.DynamicVars["Vulnerable"].BaseValue, base.Owner.Creature, this, false);
        }
        else if (IsHalf)
        {
            await DamageCmd.Attack(dmg.HalfValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["Draw"].IntValue, base.Owner, false);
        }
        else if (IsFull)
        {
            int exhaustCount = base.Owner.PlayerCombatState?.ExhaustPile.Cards.Count() ?? 0;
            await DamageCmd.Attack(dmg.FullValue * exhaustCount).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        ((PhaseDamageVar)base.DynamicVars["Damage"]).UpgradeFullBy(1m);
        PhaseDamageRowLabels.UpgradeFull(this, 1m);
        base.DynamicVars["Vulnerable"].UpgradeValueBy(1m);
        base.DynamicVars["Draw"].UpgradeValueBy(1m);
    }
}
