using LunarisMod.LunarisModCode.Cards;
using LunarisMod.LunarisModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class PhaseShift : LunarisModCard
{
    public PhaseShift() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 현재 위상 가져오기 (없으면 초승달 = 1로 시작)
        int current = base.Owner.Creature.GetPowerAmount<MoonPhasePower>();
        if (current == 0) current = 1;

        // 1→2→3→1 순환
        int next = (current % 3) + 1;

        // 기존 위상 제거
        if (base.Owner.Creature.HasPower<MoonPhasePower>())
        {
            var existing = base.Owner.Creature.GetPower<MoonPhasePower>();
            await PowerCmd.Remove(existing);
        }

        // 새 위상 적용
        await PowerCmd.Apply<MoonPhasePower>(base.Owner.Creature, next, base.Owner.Creature, this, false);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}