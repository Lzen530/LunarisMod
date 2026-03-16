using LunarisMod.LunarisModCode.Powers;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace LunarisMod.LunarisModCode.Powers;

public class MoonPhasePower : LunarisModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Amount가 0일 때만 제거 → 위상은 1~3이라 제거 안됨
    public override bool AllowNegative => true;
}