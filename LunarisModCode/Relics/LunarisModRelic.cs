using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using LunarisMod.LunarisModCode.Character;
using LunarisMod.LunarisModCode.Extensions;

namespace LunarisMod.LunarisModCode.Relics;

[Pool(typeof(LunarisModRelicPool))]
public abstract class LunarisModRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}