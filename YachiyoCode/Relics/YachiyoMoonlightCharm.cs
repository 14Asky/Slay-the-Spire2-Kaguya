using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using Yachiyo.Powers;

namespace Yachiyo.Relics;

/// 护符（稀有）：你每消耗一次协作，获得 2 点格挡。
/// 实际结算在 <see cref="YachiyoCollaborationPower.Spend"/> 里（所有协作消耗的统一入口）。
public sealed class YachiyoMoonlightCharm : YachiyoRelics
{
	/// <summary>每次消耗协作获得的格挡。</summary>
	public const decimal BlockPerSpend = 2m;

	public override RelicRarity Rarity => RelicRarity.Rare;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
	];

	public override string PackedIconPath => YachiyoRelicIcons.Icon;
	protected override string PackedIconOutlinePath => YachiyoRelicIcons.Outline;
	protected override string BigIconPath => YachiyoRelicIcons.Big;
}
