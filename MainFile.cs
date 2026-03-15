using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace LunarisMod;

[ModInitializer(nameof(Initialize))] // 모드 로딩 시 실행
public partial class MainFile : Node
{
    public const string ModId = "LunarisMod"; //At the moment, this is used only for the Logger and harmony names.

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        Harmony harmony = new(ModId);

        harmony.PatchAll();
    } // 모든 패치 클래스 자동 로드
}