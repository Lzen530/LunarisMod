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

public sealed class FullNight : LunarisModCard
{
    public FullNight() : base(3, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar("Crescent", 9m, ValueProp.Move),
        new DamageVar("Half", 7m, ValueProp.Move),
        new DamageVar("Full", 6m, ValueProp.Move),
        new BlockVar("Block", 5m, ValueProp.Move),
        new CardsVar("FullCount", 5),
        new EnergyVar("Energy", 1)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);

        if (IsCrescent)
        {
            await DamageCmd.Attack(base.DynamicVars["Crescent"].BaseValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await PowerCmd.Apply<WeakPower>(cardPlay.Target, 2, base.Owner.Creature, this, false);
            await PowerCmd.Apply<VulnerablePower>(cardPlay.Target, 2, base.Owner.Creature, this, false);
        }
        else if (IsHalf)
        {
            foreach (var enemy in base.Owner.Creature.CombatState.Enemies)
                await DamageCmd.Attack(base.DynamicVars["Half"].BaseValue).FromCard(this).Targeting(enemy).Execute(choiceContext);
            base.Owner.PlayerCombatState?.GainEnergy(base.DynamicVars["Energy"].IntValue);
            await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay, false);
        }
        else if (IsFull)
        {
            for (int i = 0; i < base.DynamicVars["FullCount"].IntValue; i++)
                await DamageCmd.Attack(base.DynamicVars["Full"].BaseValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Crescent"].UpgradeValueBy(6m);
        base.DynamicVars["Energy"].UpgradeValueBy(1m);
        base.DynamicVars["Block"].UpgradeValueBy(3m);
        base.DynamicVars["FullCount"].UpgradeValueBy(1m);
    }
}