using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Yachiyo.Character;
using Yachiyo.Extensions;

namespace Yachiyo.Potions;

/// <summary>月见八千代药水基类：统一药水池归属与图标路径（缺图时返回 null，走游戏原生回落）。</summary>
[Pool(typeof(YachiyoPotionPool))]
public abstract class YachiyoPotions : CustomPotionModel
{
	private string Entry => Id.Entry.RemovePrefix().ToLowerInvariant();

	public override string? CustomPackedImagePath
		=> $"{Entry}.png".PotionImagePath().ExistsOrNull();

	public override string? CustomPackedOutlinePath
		=> $"{Entry}_outline.png".PotionImagePath().ExistsOrNull();

	public override string? CustomLargeImagePath
		=> $"{Entry}.png".BigPotionImagePath().ExistsOrNull();
}
