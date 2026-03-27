using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class NightTide : LunarisModCard
{
    public NightTide() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        DynamicVars is not null && DynamicVars.TryGetValue("NoExhaust", out var nx) && nx.IntValue > 0
            ? []
            : [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar("NoExhaust", 0),
        new BlockVar("CrescentBlock", 7m, ValueProp.Move),
        new CardsVar("CrescentDraw", 2),
        new BlockVar("HalfBlock", 10m, ValueProp.Move),
        new CardsVar("HalfDraw", 2),
        new BlockVar("FullBlock", 14m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        if (IsCrescent)
        {
            await CreatureCmd.GainBlock(base.Owner.Creature, (BlockVar)base.DynamicVars["CrescentBlock"], cardPlay, false);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["CrescentDraw"].IntValue, base.Owner, false);
        }
        else if (IsFull)
            await CreatureCmd.GainBlock(base.Owner.Creature, (BlockVar)base.DynamicVars["FullBlock"], cardPlay, false);
        else
        {
            await CreatureCmd.GainBlock(base.Owner.Creature, (BlockVar)base.DynamicVars["HalfBlock"], cardPlay, false);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["HalfDraw"].IntValue, base.Owner, false);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["NoExhaust"].UpgradeValueBy(1m);
        base.DynamicVars["CrescentBlock"].UpgradeValueBy(3m);
        base.DynamicVars["HalfBlock"].UpgradeValueBy(3m);
        base.DynamicVars["FullBlock"].UpgradeValueBy(5m);
    }
}
