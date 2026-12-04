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
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 疾驰（罕见 · 1 费 · 技能）：进入作战形态，从抽牌堆中选择{Cards:diff()}张攻击牌加入手牌，
/// 这些牌的费用在打出前 -1（打出后恢复原费）。升级：选牌 +1。
public sealed class YachiyoSprint() : YachiyoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBattleFormPower>(),
			HoverTipFactory.FromPower<YachiyoFormPower>()
		};
	}

	/// <summary>【固有】：每场战斗第一回合必上手。</summary>
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Innate];

	protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Battle, this);

		int picks = DynamicVars.Cards.IntValue;

		List<CardModel> picked = (await CardSelectCmd.FromCombatPile(
			choiceContext,
			PileType.Draw.GetPile(Owner),
			Owner,
			new CardSelectorPrefs(SelectionScreenPrompt, picks),
			c => c.Type == CardType.Attack)).ToList();

		// 抽到的攻击牌：费用只在打出前 -1，打出后恢复原费（不是本场永久减费）
		foreach (CardModel card in picked)
			card.EnergyCost.AddUntilPlayed(-1, reduceOnly: true);

		if (picked.Count > 0)
			await CardPileCmd.Add(picked.AsEnumerable().Reverse(), PileType.Hand, CardPilePosition.Top, null, false);
	}

	/// <summary>升级：费用 1 → 0。</summary>
	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
