using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Powers;

/// <summary>다음 플레이어 턴 시작 시 에너지·힘·민첩을 부여하고 제거됩니다.</summary>
public sealed class LunarisCovenantNextTurnPower : LunarisModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int StrBonus { get; set; }
    public int DexBonus { get; set; }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        if (player.PlayerCombatState == null)
            return;

        player.PlayerCombatState.GainEnergy(Amount);

        if (StrBonus != 0)
            await PowerCmd.Apply<StrengthPower>([Owner], StrBonus, Owner, null, false);
        if (DexBonus != 0)
            await PowerCmd.Apply<DexterityPower>([Owner], DexBonus, Owner, null, false);

        PowerModel? self = Owner.GetPower<LunarisCovenantNextTurnPower>();
        if (self != null)
            await PowerCmd.Remove(self);
    }
}
