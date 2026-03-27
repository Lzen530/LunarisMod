using LunarisMod.LunarisModCode.Powers;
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

public sealed class TidalAscension : LunarisModCard
{
    public TidalAscension() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StrengthPower>("Strength", 2m),
        new PowerVar<DexterityPower>("Dexterity", 2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        int str = (int)base.DynamicVars["Strength"].BaseValue;
        int dex = (int)base.DynamicVars["Dexterity"].BaseValue;

        var self = base.Owner.Creature;

        await PowerCmd.Apply<StrengthPower>([self], str, self, this, false);
        await PowerCmd.Apply<DexterityPower>([self], dex, self, this, false);

        await PowerCmd.Apply<LunarisThisTurnStrDexPower>([self], 1, self, this, false);
        var mark = base.Owner.Creature.GetPower<LunarisThisTurnStrDexPower>();
        if (mark != null)
        {
            mark.StrToRemove = str;
            mark.DexToRemove = dex;
        }
    }

    protected override void OnUpgrade() => base.EnergyCost.UpgradeBy(-1);
}
