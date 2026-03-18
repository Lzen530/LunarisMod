using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using LunarisMod.LunarisModCode.Character;
using LunarisMod.LunarisModCode.Extensions;
using LunarisMod.LunarisModCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace LunarisMod.LunarisModCode.Cards;

[Pool(typeof(LunarisModCardPool))]
public abstract class LunarisModCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    //이미지 크기:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    public override string CustomPortraitPath => null!;//$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190

    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    public override string PortraitPath => CardModel.MissingPortraitPath;//$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string BetaPortraitPath => CardModel.MissingPortraitPath;//$"beta/{Id.Entry.ToLowerInvariant()}.png".CardImagePath();
    
    // 현재 위상 가져오기
    protected int CurrentPhase => Owner.Creature.GetPowerAmount<MoonPhasePower>();
    protected bool IsCrescent => CurrentPhase == 1;
    protected bool IsHalf => CurrentPhase == 2;
    protected bool IsFull => CurrentPhase == 3;
}