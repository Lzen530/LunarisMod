using BaseLib.Abstracts;
using BaseLib.Extensions;
using LunarisMod.LunarisModCode.Extensions;

namespace LunarisMod.LunarisModCode.Powers;

public abstract class LunarisModPower : CustomPowerModel
{
    //Loads from LunarisMod/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}