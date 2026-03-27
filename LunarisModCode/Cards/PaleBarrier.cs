using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class PaleBarrier : LunarisModCard
{
    public PaleBarrier() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        var cs = base.Owner.Creature.CombatState;
        if (cs == null)
            return;

        foreach (var enemy in cs.Enemies)
        {
            int b = enemy.Block;
            if (b > 0)
                await CreatureCmd.LoseBlock(enemy, b);

            if (enemy.HasPower<ArtifactPower>())
            {
                var art = enemy.GetPower<ArtifactPower>();
                if (art != null)
                    await PowerCmd.Remove(art);
            }
        }
    }

    protected override void OnUpgrade() => base.EnergyCost.UpgradeBy(-1);
}
