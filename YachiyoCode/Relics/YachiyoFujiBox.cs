using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using Yachiyo.Powers;

namespace Yachiyo.Relics;

/// 福币收纳盒（商店）：你每消耗 1 层旋律或协作时，获得 1 枚金币。
public sealed class YachiyoFujiBox : YachiyoRelics
{
	public const decimal GoldPerLayer = 1m;

	public override RelicRarity Rarity => RelicRarity.Shop;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoMelodyPower>(),
		HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
	];

	public override string PackedIconPath => YachiyoRelicIcons.Icon;
	protected override string PackedIconOutlinePath => YachiyoRelicIcons.Outline;
	protected override string BigIconPath => YachiyoRelicIcons.Big;
}
