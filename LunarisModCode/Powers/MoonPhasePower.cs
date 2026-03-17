using LunarisMod.LunarisModCode.Cards;
using LunarisMod.LunarisModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Players;

namespace LunarisMod.LunarisModCode.Powers;

public class MoonPhasePower : LunarisModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => true;

    // 위상에 따라 타이틀 변경
    public override LocString Title => Amount switch
    {
        1 => new LocString("powers", "LUNARISMOD-MOON_PHASE_POWER.title.crescent"),
        2 => new LocString("powers", "LUNARISMOD-MOON_PHASE_POWER.title.half"),
        3 => new LocString("powers", "LUNARISMOD-MOON_PHASE_POWER.title.full"),
        _ => base.Title
    };

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        if (player.PlayerCombatState == null)
            return;

        bool hasInHand = player.PlayerCombatState.AllCards
            .OfType<PhaseShift>()
            .Any(c => c.Pile?.Type == PileType.Hand);

        if (!hasInHand)
        {
            PhaseShift? phaseShift = player.PlayerCombatState.AllCards
                .OfType<PhaseShift>()
                .FirstOrDefault(c => c.Pile?.Type != PileType.Hand);

            if (phaseShift != null)
            {
                await CardPileCmd.Add(phaseShift, PileType.Hand, CardPilePosition.Bottom, null, false);
            }
        }
    }
}