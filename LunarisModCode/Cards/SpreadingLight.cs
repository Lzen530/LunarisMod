using LunarisMod.LunarisModCode.Cards;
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

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar("Crescent", 5m, ValueProp.Move),
        new DamageVar("Half", 6m, ValueProp.Move),
        new DamageVar("Full", 2m, ValueProp.Move),
        new DamageVar("FullCount", 3m, ValueProp.Move)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);

        if (IsCrescent)
        {
            await DamageCmd.Attack(base.DynamicVars["Crescent"].BaseValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            foreach (var player in base.Owner.Creature.CombatState.Players)
                await CardPileCmd.Draw(choiceContext, 1, player, false);
        }
        else if (IsHalf)
        {
            await DamageCmd.Attack(base.DynamicVars["Half"].BaseValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await PowerCmd.Apply<StrengthPower>(base.Owner.Creature, 1, base.Owner.Creature, this, false);
        }
        else if (IsFull)
        {
            foreach (var enemy in base.Owner.Creature.CombatState.Enemies)
                for (int i = 0; i < (int)base.DynamicVars["FullCount"].BaseValue; i++)
                    await DamageCmd.Attack(base.DynamicVars["Full"].BaseValue).FromCard(this).Targeting(enemy).Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Crescent"].UpgradeValueBy(3m);
        base.DynamicVars["Half"].UpgradeValueBy(3m);
        base.DynamicVars["FullCount"].UpgradeValueBy(1m);
    }
}