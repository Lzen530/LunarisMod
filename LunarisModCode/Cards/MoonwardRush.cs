using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LunarisMod.LunarisModCode.Cards;

public sealed class MoonwardRush : LunarisModCard
{
    public MoonwardRush() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar("Draw", 3)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        var pcs = base.Owner.PlayerCombatState;
        if (pcs != null)
        {
            await CardPileCmd.ShuffleIfNecessary(choiceContext, base.Owner);
            var deck = pcs.DrawPile.Cards.ToList();
            if (deck.Count > 0)
            {
                var deckSet = new HashSet<CardModel>(deck);
                // 전투 중에는 ChooseACardScreen 계열이 열리지 않는 경우가 있어 SimpleGrid(1장)로 선택
                var prefs = new CardSelectorPrefs(new LocString("", ""), 1, 1);
                var pickedList = await CardSelectCmd.FromSimpleGrid(choiceContext, deck, base.Owner, prefs);
                var picked = pickedList?.FirstOrDefault();
                if (picked != null && deckSet.Contains(picked))
                    await CardCmd.Exhaust(choiceContext, picked, false, false);
            }
        }

        await CardPileCmd.Draw(choiceContext, base.DynamicVars["Draw"].IntValue, base.Owner, false);
    }

    protected override void OnUpgrade() => base.DynamicVars["Draw"].UpgradeValueBy(1m);
}
