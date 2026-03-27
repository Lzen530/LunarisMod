using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Powers;

/// <summary>다음 턴 시작 시 카드를 뽑은 뒤 이 파워를 제거합니다.</summary>
public sealed class LunarisDrawNextTurnPower : LunarisModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        if (player.PlayerCombatState == null)
            return;

        int n = Amount;
        if (n <= 0)
            return;

        await CardPileCmd.Draw(choiceContext, n, player, false);

        if (Owner.HasPower<LunarisDrawNextTurnPower>())
        {
            PowerModel? p = Owner.GetPower<LunarisDrawNextTurnPower>();
            if (p != null)
                await PowerCmd.Remove(p);
        }
    }
}
