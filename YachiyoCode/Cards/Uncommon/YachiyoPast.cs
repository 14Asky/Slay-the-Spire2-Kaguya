using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Cards.Uncommon;

/// 今昔（罕见 · 1 费 · 技能）：获得{Block:diff()}点格挡，选择{消耗堆}中的 1 张{残响}牌置于抽牌堆顶部。{记忆}。
/// 升级：格挡 7 → 9，检索词条由「残响」改为「记忆」。
public sealed class YachiyoPast() : YachiyoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(7, ValueProp.Move),
		new IfUpgradedVar(UpgradeDisplay.Normal)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardBlock(this, cardPlay);

		// 未升级：检索「残响」；升级后：检索「记忆」——两者是不同的词条
		bool searchMemory = IsUpgraded;

		bool Match(CardModel card) => searchMemory
			? card.Keywords.Contains(YachiyoKeywords.Memory)
			: card.Keywords.Contains(YachiyoKeywords.Echo);

		var exhaustPile = PileType.Exhaust.GetPile(Owner);
		if (!exhaustPile.Cards.Any(Match))
			return;

		List<CardModel> picked = (await CardSelectCmd.FromCombatPile(
			choiceContext,
			exhaustPile,
			Owner,
			new CardSelectorPrefs(SelectionScreenPrompt, 1),
			Match)).ToList();

		if (picked.Count > 0)
			await CardPileCmd.Add(picked, PileType.Draw, CardPilePosition.Top, null, false);
	}

	/// <summary>升级：格挡 7 → 9，检索词条由「残响」改为「记忆」。</summary>
	protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2m);
}
