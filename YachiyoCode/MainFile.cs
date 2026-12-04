using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace Yachiyo;

/// 月见八千代 mod 入口。
/// 合并进 Kaguya 主 mod 后：Harmony 补丁由 KaguyaModInitializer 统一 PatchAll，
/// 这里不再声明 [ModInitializer]，只保留 HUD 注册，由 Kaguya 入口调用。
public class MainFile
{
    public const string ModId = "Yachiyo";

    public static Logger Logger { get; } = new Logger(ModId, LogType.Generic);

    /// <summary>由 KaguyaModInitializer 在 PatchAll 之后调用。</summary>
    public static void Initialize()
    {
        // 旋律 HUD（战斗界面左侧）
        Yachiyo.UI.YachiyoCombatHud.Register();
        Logger.Info("[Yachiyo] 月见八千代内容已合并进 Kaguya，HUD 注册完成");
    }
}
