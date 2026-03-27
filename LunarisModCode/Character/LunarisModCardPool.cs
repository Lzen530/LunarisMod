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
        ModelDb.Card<PhaseShift>(),
        ModelDb.Card<MoonCycle>(),
        ModelDb.Card<WaningMoonlight>(),
        ModelDb.Card<DimEcho>(),
        ModelDb.Card<LeftTrace>(),
        ModelDb.Card<SpreadingLight>(),
        ModelDb.Card<SleepingShadow>(),
        ModelDb.Card<SmallGlow>(),
        ModelDb.Card<FullNight>(),
        ModelDb.Card<FadingVeil>(),
        ModelDb.Card<RemainingTrace>(),
        ModelDb.Card<FlowingPath>(),
        ModelDb.Card<MoonGlimmer>(),
        ModelDb.Card<LunarShelter>(),
        ModelDb.Card<TidalPull>(),
        ModelDb.Card<QuietRipple>(),
        ModelDb.Card<NightShroud>(),
        ModelDb.Card<SilverMist>(),
        ModelDb.Card<EclipseGuard>(),
        ModelDb.Card<WaxingWill>(),
        ModelDb.Card<Starfall>(),
        ModelDb.Card<MoonriseSurge>(),
        ModelDb.Card<Moonripple>(),
        ModelDb.Card<DuskVeil>(),
        ModelDb.Card<GlowWisp>(),
        ModelDb.Card<TideRest>(),
        ModelDb.Card<LunarDraft>(),
        ModelDb.Card<PaleBarrier>(),
        ModelDb.Card<CraterLight>(),
        ModelDb.Card<HalfMoonWall>(),
        ModelDb.Card<NebulaDraw>(),
        ModelDb.Card<ChillBeam>(),
        ModelDb.Card<WaningDodge>(),
        ModelDb.Card<GibbousGuard>(),
        ModelDb.Card<SurgeTide>(),
        ModelDb.Card<DuskBarrier>(),
        ModelDb.Card<ApogeeBurst>(),
        ModelDb.Card<SeleniteFocus>(),
        ModelDb.Card<NightTide>(),
        ModelDb.Card<MoonwardRush>(),
        ModelDb.Card<LunarisCovenant>(),
        ModelDb.Card<EclipseCrown>(),
        ModelDb.Card<StarlitPact>(),
        ModelDb.Card<TidalAscension>()
    ];
}