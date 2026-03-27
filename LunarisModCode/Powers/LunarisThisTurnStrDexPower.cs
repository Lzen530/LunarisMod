using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Powers;

/// <summary>플레이어 턴 시작 시 힘·민첩을 제거합니다(이전 턴에 부여된 임시 보너스).</summary>
public sealed class LunarisThisTurnStrDexPower : LunarisModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int StrToRemove { get; set; }
    public int DexToRemove { get; set; }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        if (StrToRemove != 0)
            await PowerCmd.Apply<StrengthPower>([Owner], -StrToRemove, Owner, null, false);
        if (DexToRemove != 0)
            await PowerCmd.Apply<DexterityPower>([Owner], -DexToRemove, Owner, null, false);

        PowerModel? self = Owner.GetPower<LunarisThisTurnStrDexPower>();
        if (self != null)
            await PowerCmd.Remove(self);
    }
}
