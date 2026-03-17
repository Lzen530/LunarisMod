using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using LunarisMod.LunarisModCode.Relics;
using System.Collections.Generic;

[HarmonyPatch(typeof(TouchOfOrobas), "RefinementUpgrades", MethodType.Getter)]
public static class TouchOfOrobasPatch
{
    public static void Postfix(ref Dictionary<ModelId, RelicModel> __result)
    {
        __result[ModelDb.Relic<MoonlightRelic>().Id] = ModelDb.Relic<MoonlightRelicUpgraded>();
    }
}