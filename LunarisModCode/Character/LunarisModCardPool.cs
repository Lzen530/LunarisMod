using BaseLib.Abstracts;
using Godot;
using LunarisMod.LunarisModCode.Cards;
using MegaCrit.Sts2.Core.Models;

namespace LunarisMod.LunarisModCode.Character;

public class LunarisModCardPool : CustomCardPoolModel
{
    public override string Title => LunarisMod.CharacterId;
    public override string EnergyColorName => LunarisMod.CharacterId;

    public override float H => 1f;
    public override float S => 1f;
    public override float V => 1f;

    public override Color DeckEntryCardColor => new("ffffff");
    public override bool IsColorless => false;

    protected override CardModel[] GenerateAllCards() =>
    [
        ModelDb.Card<PhaseShift>(), //위상 전환
        ModelDb.Card<MoonCycle>(),  //달의 순환
        ModelDb.Card<WaningMoonlight>(),    //기우는 달빛
        ModelDb.Card<DimEcho>(),    //흐릿한 메아리
        ModelDb.Card<LeftTrace>(),  //남겨진 잔영
        ModelDb.Card<SpreadingLight>(), //번지는 빛
        ModelDb.Card<SleepingShadow>(), //잠든 그림자
        ModelDb.Card<SmallGlow>(),  //작은 잔광
        ModelDb.Card<FullNight>(),  //가득찬 밤
        ModelDb.Card<FadingVeil>(), //기운 장막
        ModelDb.Card<RemainingTrace>(), //남은 흔적
        ModelDb.Card<FlowingPath>() //흐르는 궤적
    ];
}