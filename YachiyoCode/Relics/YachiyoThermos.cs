using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Powers;

namespace Yachiyo.Relics;

/// 保温杯（罕见）：你每消耗 2 张牌，获得 1 层旋律。
public sealed class YachiyoThermos : YachiyoRelics
{
	/// <summary>每消耗多少张牌获得 1 层旋律。</summary>
	public const int CardsPerMelody = 2;

	/// <summary>距上一次结算已消耗的牌数。</summary>
	private int _exhaustedCards;

	public override RelicRarity Rarity => RelicRarity.Uncommon;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoMelodyPower>(),
	];

	public override string PackedIconPath => YachiyoRelicIcons.Icon;
	protected override string PackedIconOutlinePath => YachiyoRelicIcons.Outline;
	protected override string BigIconPath => YachiyoRelicIcons.Big;

	public override async Task BeforeCombatStart()
	{
		await base.BeforeCombatStart();

		_exhaustedCards = 0;
	}

	public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
	{
		await base.AfterCardExhausted(choiceContext, card, causedByEthereal);

		Creature? self = Owner?.Creature;
		if (self == null || card == null || card.Owner != Owner)
			return;

		_exhaustedCards++;
		if (_exhaustedCards < CardsPerMelody)
			return;

		_exhaustedCards -= CardsPerMelody;
		await YachiyoMelodyPower.Gain(choiceContext, self, 1m, self, null);
	}
}
