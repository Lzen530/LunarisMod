using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class SmallGlow : LunarisModCard
{
    public SmallGlow() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override bool IsPlayable => !IsHalf;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PhaseDamageVar("Damage", 4m, 0m, 3m, ValueProp.Move),
        ..PhaseDamageRowLabels.Create(4m, 0m, 3m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
        var dmg = (PhaseDamageVar)base.DynamicVars["Damage"];

        if (IsCrescent)
        {
            await DamageCmd.Attack(dmg.CrescentValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            foreach (var player in base.Owner.Creature.CombatState.Players)
                player.PlayerCombatState?.GainEnergy(1);
        }
        else if (IsFull)
        {
            for (int i = 0; i < 3; i++)
                await DamageCmd.Attack(dmg.FullValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
        }
    }

    protected override void OnUpgrade() => base.EnergyCost.UpgradeBy(-1);
}
