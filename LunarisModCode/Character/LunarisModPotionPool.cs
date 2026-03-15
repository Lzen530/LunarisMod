using BaseLib.Abstracts;
using Godot;

namespace LunarisMod.LunarisModCode.Character;

public class LunarisModPotionPool : CustomPotionPoolModel
{
    public override string EnergyColorName => LunarisMod.CharacterId;
    public override Color LabOutlineColor => LunarisMod.Color;
}