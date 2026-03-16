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
        ModelDb.Card<PhaseShift>()
    ];
}