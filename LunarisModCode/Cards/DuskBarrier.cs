using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class DuskBarrier : LunarisModCard
{
    public DuskBarrier() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        DynamicVars is not null && DynamicVars.TryGetValue("RetainKw", out var r) && r.IntValue > 0
            ? [CardKeyword.Retain]
            : [];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar("Block", 15m, ValueProp.Move),
        new CardsVar("RetainKw", 0)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay, false);
        await CardPileCmd.Add(this, PileType.Hand, CardPilePosition.Bottom, null, false);
    }

    protected override void OnUpgrade() => base.DynamicVars["RetainKw"].UpgradeValueBy(1m);
}
