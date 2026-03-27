using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class FadingVeil : LunarisModCard
{
    public FadingVeil() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override bool IsPlayable => !IsCrescent;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PhaseDamageVar("Damage", 0m, 6m, 2m, ValueProp.Move),
        ..PhaseDamageRowLabels.Create(0m, 6m, 2m, ValueProp.Move),
        new BlockVar("Block", 12m, ValueProp.Move),
        new CardsVar("FullCount", 3)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
        var dmg = (PhaseDamageVar)base.DynamicVars["Damage"];

        if (IsHalf)
        {
            await DamageCmd.Attack(dmg.HalfValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay, false);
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
        ((PhaseDamageVar)base.DynamicVars["Damage"]).UpgradeHalfBy(2m);
        PhaseDamageRowLabels.UpgradeHalf(this, 2m);
        base.DynamicVars["Block"].UpgradeValueBy(3m);
        base.DynamicVars["FullCount"].UpgradeValueBy(1m);
    }
}
