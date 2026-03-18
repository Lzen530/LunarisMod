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

public sealed class SleepingShadow : LunarisModCard
{
    public SleepingShadow() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override bool IsPlayable => !IsFull;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar("Crescent", 6m, ValueProp.Move),
        new DamageVar("Half", 6m, ValueProp.Move),
        new BlockVar("Block", 5m, ValueProp.Move),
        new PowerVar<StrengthPower>("Strength", 1m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);

        if (IsCrescent)
        {
            await DamageCmd.Attack(base.DynamicVars["Crescent"].BaseValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await PowerCmd.Apply<StrengthPower>(cardPlay.Target, -base.DynamicVars["Strength"].BaseValue, base.Owner.Creature, this, false);
        }
        else if (IsHalf)
        {
            await DamageCmd.Attack(base.DynamicVars["Half"].BaseValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay, false);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Strength"].UpgradeValueBy(1m);
        base.DynamicVars["Block"].UpgradeValueBy(3m);
    }
}