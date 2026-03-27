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

public sealed class EclipseCrown : LunarisModCard
{
    public EclipseCrown() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<StrengthPower>("StrengthDown", 3m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        var cs = base.Owner.Creature.CombatState;
        if (cs == null)
            return;

        var amt = -base.DynamicVars["StrengthDown"].BaseValue;
        foreach (var enemy in cs.Enemies)
            await PowerCmd.Apply<StrengthPower>(enemy, amt, base.Owner.Creature, this, false);
    }

    protected override void OnUpgrade() => base.DynamicVars["StrengthDown"].UpgradeValueBy(1m);
}
