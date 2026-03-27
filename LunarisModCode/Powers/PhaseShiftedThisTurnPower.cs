using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Powers;

/// <summary>이번 턴에 위상 전환을 했음을 표시. 다음 플레이어 턴 시작 시 제거됩니다.</summary>
public sealed class PhaseShiftedThisTurnPower : LunarisModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        PowerModel? p = Owner.GetPower<PhaseShiftedThisTurnPower>();
        if (p != null)
            await PowerCmd.Remove(p);
    }
}
