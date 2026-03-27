using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class CraterLight : LunarisModCard
{
    public CraterLight() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar("CrescentBlock", 5m, ValueProp.Move),
        new CardsVar("CrescentDraw", 2),
        new BlockVar("HalfBlock", 7m, ValueProp.Move),
        new CardsVar("HalfDraw", 1),
        new BlockVar("FullBlock", 10m, ValueProp.Move)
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
        base.DynamicVars["CrescentBlock"].UpgradeValueBy(3m);
        base.DynamicVars["CrescentDraw"].UpgradeValueBy(1m);
        base.DynamicVars["HalfBlock"].UpgradeValueBy(3m);
        base.DynamicVars["FullBlock"].UpgradeValueBy(3m);
    }
}
