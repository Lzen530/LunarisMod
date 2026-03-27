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

public sealed class ChillBeam : LunarisModCard
{
    public ChillBeam() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new DamageVar("HpLoss", 4m, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move),
            new PowerVar<VulnerablePower>("Vulnerable", 1m)
        ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        var cs = base.Owner.Creature.CombatState;
        if (cs == null)
            return;

        var hpLoss = (MegaCrit.Sts2.Core.Localization.DynamicVars.DamageVar)base.DynamicVars["HpLoss"];
        var vuln = base.DynamicVars["Vulnerable"].BaseValue;
        foreach (var enemy in cs.Enemies)
        {
            await CreatureCmd.Damage(choiceContext, enemy, hpLoss, this);
            await PowerCmd.Apply<VulnerablePower>(enemy, vuln, base.Owner.Creature, this, false);
        }
    }

    protected override void OnUpgrade() => base.EnergyCost.UpgradeBy(-1);
}
