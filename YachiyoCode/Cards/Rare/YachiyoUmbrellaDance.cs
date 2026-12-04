using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 伞舞（稀有 · 1 费 · 技能）：本回合你的攻击牌不消耗{协作}；回合结束时{协作}减半。
/// 作战形态下，用{伞切}填满你的手牌，并使其耗能减少 1。消耗。
/// 升级：去除【消耗】。
public sealed class YachiyoUmbrellaDance() : YachiyoCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return
		[
			HoverTipFactory.FromCard<Token.YachiyoUmbrellaSlash>(),
			HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
			HoverTipFactory.FromPower<YachiyoFreeAttackPower>()
		];
	}

	/// <summary>基础带【消耗】；升级后由 OnUpgrade 去除。</summary>
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 本回合内攻击牌不消耗协作；回合结束时由这个能力统一把协作减半
		await PowerCmd.Apply<YachiyoFreeAttackPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

		// 只有作战形态才会用伞切填满手牌
		if (YachiyoFormPower.GetForm(Owner.Creature) != YachiyoFormPower.Form.Battle)
			return;

		if (CombatState is not { } combatState)
			return;

		int space = CardPile.MaxCardsInHand - CardPile.GetCards(Owner, PileType.Hand).Count();
		if (space <= 0)
			return;

		List<CardModel> filled = [];
		for (int i = 0; i < space; i++)
		{
			CardModel slash = combatState.CreateCard<Token.YachiyoUmbrellaSlash>(Owner);

			// 生成出来的伞切：费用只在打出前 -1
			slash.EnergyCost.AddUntilPlayed(-1, reduceOnly: true);
			filled.Add(slash);
		}

		await CardPileCmd.AddGeneratedCardsToCombat(filled, PileType.Hand, Owner);
	}

	/// <summary>升级：去除【消耗】。</summary>
	protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}
