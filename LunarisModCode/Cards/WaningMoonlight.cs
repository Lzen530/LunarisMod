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

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PhaseDamageVar("Damage", 6m, 5m, 5m, ValueProp.Move),
        ..PhaseDamageRowLabels.Create(6m, 5m, 5m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
        var dmg = (PhaseDamageVar)base.DynamicVars["Damage"];

        if (IsCrescent)
        {
            await DamageCmd.Attack(dmg.CrescentValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await PowerCmd.Apply<StrengthPower>(cardPlay.Target, -1, base.Owner.Creature, this, false);
        }
        else if (IsHalf)
        {
            await DamageCmd.Attack(dmg.HalfValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await PowerCmd.Apply<EnergyNextTurnPower>(base.Owner.Creature, 1, base.Owner.Creature, this, false);
        }
        else if (IsFull)
        {
            for (int i = 0; i < 2; i++)
                await DamageCmd.Attack(dmg.FullValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        var dmg = (PhaseDamageVar)base.DynamicVars["Damage"];
        dmg.UpgradeCrescentBy(3m);
        dmg.UpgradeHalfBy(3m);
        dmg.UpgradeFullBy(1m);
        PhaseDamageRowLabels.UpgradeCrescent(this, 3m);
        PhaseDamageRowLabels.UpgradeHalf(this, 3m);
        PhaseDamageRowLabels.UpgradeFull(this, 1m);
    }
}
