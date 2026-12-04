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

namespace Yachiyo.Cards.Uncommon;

/// 沉溺（罕见 · 4 费 · 技能）：本回合你每打出1张牌，本牌耗能减少1能量。
/// 抽{Cards:diff()}张牌；抽到的牌中每张技能牌使你获得1层旋律，每张攻击牌使你获得1层协作。
/// 升级：费用 4 → 3。
public sealed class YachiyoIndulge() : YachiyoCard(4, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromPower<YachiyoCollaborationPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		List<CardModel> drawn = (await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner)).ToList();

		int skills = drawn.Count(c => c.Type == CardType.Skill);
		int attacks = drawn.Count(c => c.Type == CardType.Attack);

		if (skills > 0)
			await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature, skills, Owner.Creature, this);

		if (attacks > 0)
			await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, Owner.Creature, attacks, Owner.Creature, this);
	}

	/// <summary>本回合每打出一张牌，这张牌在手牌里就更便宜（打出前一省一次）。</summary>
	public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayed(choiceContext, cardPlay);

		if (Owner?.Creature == null || cardPlay.Player != Owner)
			return;

		// 不看所在牌堆：只要本牌在战斗牌堆里，打出一张牌就减 1 费
		// （抽牌堆 / 弃牌堆 / 消耗堆都生效；打出后由 UntilPlayed 自动还原）
		if (ReferenceEquals(cardPlay.Card, this))
			return;

		EnergyCost.AddThisTurnOrUntilPlayed(-1, reduceOnly: true);
	}

	/// <summary>升级：费用 4 → 3。</summary>
	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
