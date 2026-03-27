using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Powers;

/// <summary>표시된 카드를 한 번 플레이하면 에너지를 환급합니다(환급량은 Amount에 저장). 다음 턴 시작 시 제거됩니다.</summary>
public sealed class LunarisFreeCardOncePower : LunarisModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public CardModel? MarkedCard { get; set; }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (MarkedCard == null || cardPlay.Card != MarkedCard)
            return;

        int refund = Amount;
        if (refund > 0)
            Owner.Player?.PlayerCombatState?.GainEnergy(refund);

        PowerModel? self = Owner.GetPower<LunarisFreeCardOncePower>();
        if (self != null)
            await PowerCmd.Remove(self);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        PowerModel? self = Owner.GetPower<LunarisFreeCardOncePower>();
        if (self != null)
            await PowerCmd.Remove(self);
    }
}
