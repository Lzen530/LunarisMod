using LunarisMod.LunarisModCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Players;

namespace LunarisMod.LunarisModCode.Powers;

public class MoonCyclePower : LunarisModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private bool _usedInCrescent = false;
    private bool _usedInHalf = false;
    private bool _usedInFull = false;

    // 턴 시작 시 초기화
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        _usedInCrescent = false;
        _usedInHalf = false;
        _usedInFull = false;
    }

    // 카드 사용 시 현재 위상 체크
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int phase = Owner.GetPowerAmount<MoonPhasePower>();

        switch (phase)
        {
            case 1: _usedInCrescent = true; break;
            case 2: _usedInHalf = true; break;
            case 3: _usedInFull = true; break;
        }

        // 3가지 모두 체크되면 에너지 3 회복
        if (_usedInCrescent && _usedInHalf && _usedInFull)
        {
            _usedInCrescent = false;
            _usedInHalf = false;
            _usedInFull = false;
            this.Flash();
            Owner.Player?.PlayerCombatState?.GainEnergy(3);
        }
    }
}