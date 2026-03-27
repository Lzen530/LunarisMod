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

public sealed class SpreadingLight : LunarisModCard
{
    public SpreadingLight() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PhaseDamageVar("Damage", 5m, 6m, 2m, ValueProp.Move),
        ..PhaseDamageRowLabels.Create(5m, 6m, 2m, ValueProp.Move),
        new CardsVar("FullCount", 3)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
        var dmg = (PhaseDamageVar)base.DynamicVars["Damage"];

        if (IsCrescent)
        {
            await DamageCmd.Attack(dmg.CrescentValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            foreach (var player in base.Owner.Creature.CombatState.Players)
                await CardPileCmd.Draw(choiceContext, 1, player, false);
        }
        else if (IsHalf)
        {
            await DamageCmd.Attack(dmg.HalfValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await PowerCmd.Apply<StrengthPower>(base.Owner.Creature, 1, base.Owner.Creature, this, false);
        }
        else if (IsFull)
        {
            foreach (var enemy in base.Owner.Creature.CombatState.Enemies)
                for (int i = 0; i < base.DynamicVars["FullCount"].IntValue; i++)
                    await DamageCmd.Attack(dmg.FullValue).FromCard(this).Targeting(enemy).Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        var dmg = (PhaseDamageVar)base.DynamicVars["Damage"];
        dmg.UpgradeCrescentBy(3m);
        dmg.UpgradeHalfBy(3m);
        PhaseDamageRowLabels.UpgradeCrescent(this, 3m);
        PhaseDamageRowLabels.UpgradeHalf(this, 3m);
        base.DynamicVars["FullCount"].UpgradeValueBy(1m);
    }
}
