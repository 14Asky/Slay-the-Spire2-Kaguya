using BaseLib.Extensions;
using Yachiyo.Extensions;

namespace Yachiyo.Relics;

/// <summary>
/// 新增遗物暂时复用初始遗物「月见伞」的卡图（用户要求）。
/// 以后画好专属图，把对应遗物类里的 PackedIconPath 覆写删掉即可回退到自动查找。
/// </summary>
public static class YachiyoRelicIcons
{
	public const string Shared = "yachiyo_idol_relic";

	public static string Icon => $"{Shared}.png".RelicImagePath();

	public static string Outline => $"{Shared}_outline.png".RelicImagePath();

	public static string Big => $"{Shared}.png".BigRelicImagePath();
}
