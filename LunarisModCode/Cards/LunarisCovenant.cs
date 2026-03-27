using LunarisMod.LunarisModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class LunarisCovenant : LunarisModCard
{
    private bool _hasExtraTurn;

    public LunarisCovenant() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override bool ShouldTakeExtraTurn(Player player)
    {
        return _hasExtraTurn && player == Owner;
    }

    public override Task AfterTakingExtraTurn(Player player)
    {
        if (player != Owner)
            return Task.CompletedTask;

        _hasExtraTurn = false;
        return Task.CompletedTask;
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar("Energy", 3),
        new PowerVar<StrengthPower>("Strength", 1m),
        new PowerVar<DexterityPower>("Dexterity", 1m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        int energy = base.DynamicVars["Energy"].IntValue;
        int str = (int)base.DynamicVars["Strength"].BaseValue;
        int dex = (int)base.DynamicVars["Dexterity"].BaseValue;

        await PowerCmd.Apply<LunarisCovenantNextTurnPower>(base.Owner.Creature, energy, base.Owner.Creature, this, false);
        var cov = base.Owner.Creature.GetPower<LunarisCovenantNextTurnPower>();
        if (cov != null)
        {
            cov.StrBonus = str;
            cov.DexBonus = dex;
        }

        _hasExtraTurn = true;
        PlayerCmd.EndTurn(Owner, false);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Energy"].UpgradeValueBy(1m);
        base.DynamicVars["Strength"].UpgradeValueBy(1m);
        base.DynamicVars["Dexterity"].UpgradeValueBy(1m);
    }
}
