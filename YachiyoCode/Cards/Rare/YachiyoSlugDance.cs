using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Cards.Rare;

/// 泥鳅舞（稀有 · 0 费 · 技能）：选择抽牌堆中的1张牌打出并消耗。
/// 升级：追加固有。
public sealed class YachiyoSlugDance() : YachiyoCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];


	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[] { HoverTipFactory.FromKeyword(CardKeyword.Exhaust) };
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		List<CardModel> draw = PileType.Draw.GetPile(Owner).Cards.ToList();
		if (draw.Count == 0)
			return;

		CardModel? picked = (await CardSelectCmd.FromCombatPile(
			choiceContext,
			PileType.Draw.GetPile(Owner),
			Owner,
			new CardSelectorPrefs(SelectionScreenPrompt, 1))).FirstOrDefault();

		if (picked == null)
			return;

		// 先入手再打出，打出后强制消耗
		await CardPileCmd.Add(picked, PileType.Hand, CardPilePosition.Top, null, false);
		await CardCmd.AutoPlay(choiceContext, picked, null);
		await CardCmd.Exhaust(choiceContext, picked);
	}

	/// <summary>升级：添加【固有】。</summary>
	protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
