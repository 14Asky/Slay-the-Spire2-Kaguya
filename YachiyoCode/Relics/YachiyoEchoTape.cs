using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Cards;

namespace Yachiyo.Relics;

/// 残响录音带（稀有）：你的残响牌拥有重放 1。
public sealed class YachiyoEchoTape : YachiyoRelics
{
	public override RelicRarity Rarity => RelicRarity.Rare;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromKeyword(YachiyoKeywords.Echo),
	];

	public override string PackedIconPath => YachiyoRelicIcons.Icon;
	protected override string PackedIconOutlinePath => YachiyoRelicIcons.Outline;
	protected override string BigIconPath => YachiyoRelicIcons.Big;

	public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
	{
		if (Owner == null || card?.Owner != Owner)
			return playCount;

		if (!card.Keywords.Contains(YachiyoKeywords.Echo))
			return playCount;

		return playCount + 1;
	}
}
