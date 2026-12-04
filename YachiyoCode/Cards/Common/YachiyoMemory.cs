using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Cards.Common;

/// 回忆（普通 · 0 费 · 技能）：选择弃牌堆中的{PickCount:diff()}张牌返回抽牌堆顶部。
/// 升级：选牌数 +1。
public sealed class YachiyoMemory() : YachiyoCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
	private const string PickKey = "PickCount";

	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(PickKey, 1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		int picks = (int)DynamicVars[PickKey].BaseValue;

		List<CardModel> picked = (await CardSelectCmd.FromCombatPile(
			choiceContext,
			PileType.Discard.GetPile(Owner),
			Owner,
			new CardSelectorPrefs(SelectionScreenPrompt, picks))).ToList();

		// 批量入堆：一次 Add 保持选择顺序，也避免逐张播放动画
		if (picked.Count > 0)
			// 反序传入：Top 是插入索引 0，先选的牌后插入才会留在最上面（先抽到）
			await CardPileCmd.Add(picked.AsEnumerable().Reverse(), PileType.Draw, CardPilePosition.Top, null, false);
	}

	protected override void OnUpgrade() => DynamicVars[PickKey].UpgradeValueBy(1m);
}
