using LunarisMod.LunarisModCode.Cards;
using LunarisMod.LunarisModCode.Powers;
using LunarisMod.LunarisModCode.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Relics;

public sealed class MoonlightRelic : LunarisModRelic
{
    private bool _phaseChangedThisTurn = false;
    private bool _isFirstTurn = true;

    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task BeforeCombatStart()
    {
        _phaseChangedThisTurn = false;
        _isFirstTurn = true;
        await PowerCmd.Apply<MoonPhasePower>(base.Owner.Creature, 1, base.Owner.Creature, null, false);
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is PhaseShift)
        {
            _phaseChangedThisTurn = true;
            base.Flash();
            await CardPileCmd.Draw(choiceContext, 1, base.Owner, false);
            await PowerCmd.Apply<DexterityPower>(base.Owner.Creature, 1, base.Owner.Creature, null, false);
        }
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner)
            return;

        if (_isFirstTurn)
        {
            _isFirstTurn = false;
            _phaseChangedThisTurn = false;
            return;
        }

        if (!_phaseChangedThisTurn)
        {
            base.Flash();
            base.Owner.PlayerCombatState?.GainEnergy(1);
            await PowerCmd.Apply<StrengthPower>(base.Owner.Creature, 1, base.Owner.Creature, null, false);
        }

        _phaseChangedThisTurn = false;
    }
    
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<MoonlightRelicUpgraded>();
}