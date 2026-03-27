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

public sealed class DimEcho : LunarisModCard
{
    public DimEcho() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PhaseDamageVar("Damage", 9m, 3m, 4m, ValueProp.Move),
        ..PhaseDamageRowLabels.Create(9m, 3m, 4m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
        var dmg = (PhaseDamageVar)base.DynamicVars["Damage"];

        if (IsCrescent)
        {
            await DamageCmd.Attack(dmg.CrescentValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            await PowerCmd.Apply<WeakPower>(cardPlay.Target, 2, base.Owner.Creature, this, false);
        }
        else if (IsHalf)
        {
            await DamageCmd.Attack(dmg.HalfValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            var attackCard = base.Owner.PlayerCombatState.DrawPile.Cards
                .Where(c => c.Type == CardType.Attack)
                .OrderBy(_ => Guid.NewGuid())
                .FirstOrDefault();
            if (attackCard != null)
                await CardCmd.AutoPlay(choiceContext, attackCard, cardPlay.Target);
        }
        else if (IsFull)
        {
            for (int i = 0; i < 3; i++)
                await DamageCmd.Attack(dmg.FullValue).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        ((PhaseDamageVar)base.DynamicVars["Damage"]).UpgradeCrescentBy(4m);
        PhaseDamageRowLabels.UpgradeCrescent(this, 4m);
    }
}
