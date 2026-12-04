using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Cards.Rare;

/// 水月（稀有 · 2费 · 技能）：选择1张手牌，获得它的1张复制。。
/// 升级：费用 -1。
public sealed class YachiyoMoonMirror() : YachiyoCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[] { HoverTipFactory.FromKeyword(YachiyoKeywords.Memory) };
	}

	/// <summary>基础带【消耗】；升级只降费，不移除消耗。</summary>
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		IEnumerable<CardModel> picked = await CardSelectCmd.FromHand(
			choiceContext, Owner,
			new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 1),
			c => !ReferenceEquals(c, this),
			this);

		CardModel? target = picked.FirstOrDefault();
		if (target == null)
			return;

		// 获得复制；仅当选中的是「记忆 / 残响」时，复制才额外耗能 -1（本场战斗内有效）
		CardModel clone = target.CreateClone();
		if (IsMemoryCard(target))
			clone.EnergyCost.AddThisCombat(-1, reduceOnly: true);
		await CardPileCmd.Add(clone, PileType.Hand, CardPilePosition.Top, null, false);
	}

	/// <summary>升级：费用 -1（1 → 0），【消耗】保留。</summary>
	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
