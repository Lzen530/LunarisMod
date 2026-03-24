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

public sealed class WaningMoonlight : LunarisModCard
{
    public WaningMoonlight() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get => new[] { CardKeyword.Ethereal };
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar("Crescent", 6m, ValueProp.Move),
        new DamageVar("Half", 5m, ValueProp.Move),
        new DamageVar("Full", 5m, ValueProp.Move)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);

        if (IsCrescent)
        {
            await DamageCmd.Attack(base.DynamicVars["Crescent"].BaseValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await PowerCmd.Apply<StrengthPower>(cardPlay.Target, -1, base.Owner.Creature, this, false);
        }
        else if (IsHalf)
        {
            await DamageCmd.Attack(base.DynamicVars["Half"].BaseValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await PowerCmd.Apply<EnergyNextTurnPower>(base.Owner.Creature, 1, base.Owner.Creature, this, false);
        }
        else if (IsFull)
        {
            for (int i = 0; i < 2; i++)
                await DamageCmd.Attack(base.DynamicVars["Full"].BaseValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Crescent"].UpgradeValueBy(3m);
        base.DynamicVars["Half"].UpgradeValueBy(3m);
        base.DynamicVars["Full"].UpgradeValueBy(1m);
    }
}