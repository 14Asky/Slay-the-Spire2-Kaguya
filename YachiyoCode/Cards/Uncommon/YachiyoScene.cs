using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Cards.Uncommon;

/// 光景（罕见 · 1 费 · 技能）：消耗所有手牌，每消耗1张获得{Block:diff()}点格挡。
/// 若其中有记忆牌，则将其打出而不是消耗。
/// 升级：每张格挡 3 → 4。
public sealed class YachiyoScene() : YachiyoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	/// <summary>每消耗 1 张手牌获得的格挡。</summary>
	protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(3, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 快照手牌（排除自己），后续打出/消耗会改变手牌，必须用固定列表
		List<CardModel> hand = PileType.Hand.GetPile(Owner).Cards
			.Where(c => c != null && !ReferenceEquals(c, this))
			.ToList();

		if (hand.Count == 0)
			return;

		// 先按总张数一次性给格挡，避免打出牌时数量变化影响结果
		decimal per = DynamicVars.Block.BaseValue;
		await CreatureCmd.GainBlock(Owner.Creature, per * hand.Count, ValueProp.Move, cardPlay);

		foreach (CardModel card in hand)
		{
			// 只认「记忆」牌：记忆牌打出，其余（含残响）一律消耗
			if (card.Keywords.Contains(YachiyoKeywords.Memory))
				await CardCmd.AutoPlay(choiceContext, card, null);
			else
				await CardCmd.Exhaust(choiceContext, card);
		}
	}

	/// <summary>升级：每张格挡 3 → 4。</summary>
	protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(1m);
}
