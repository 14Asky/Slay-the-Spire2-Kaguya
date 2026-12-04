using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Token;

[Pool(typeof(TokenCardPool))]
/// 高速连击（无色 Token · 1 费 · 攻击）：造成{Damage:diff()}点伤害。
/// {作战形态}下，本回合内每打出过一张攻击牌，就额外造成一次伤害。升级：费用 -1。
public sealed class YachiyoRapidCombo() : YachiyoCard(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
	/// <summary>与官方「终结」一致：卡面实时显示本回合会打几次。</summary>
	private const string HitsKey = "CalculatedHits";

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBattleFormPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(6, ValueProp.Move),
		new CalculationBaseVar(1m),        // 基础 1 次
		new CalculationExtraVar(1m),       // 每张攻击牌 +1 次
		new CalculatedHitCountVar(HitsKey).WithMultiplier((card, _) =>
		{
			// 非作战形态：不加次数（Base 1 次）
			if (card.Owner?.Creature is not { } creature)
				return 0m;

			if (YachiyoFormPower.GetForm(creature) != YachiyoFormPower.Form.Battle)
				return 0m;

			// 作战形态：本回合每打出过一张攻击牌 +1 次
			return CombatManager.Instance.History.CardPlaysFinished
				.Count((CardPlayFinishedEntry e) => e.HappenedThisTurn(card.CombatState)
												 && e.CardPlay.Card.Type == CardType.Attack
												 && e.CardPlay.Player == card.Owner);
		})
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		int hits = (int)((CalculatedVar)DynamicVars[HitsKey]).Calculate(cardPlay.Target);
		if (hits < 1)
			hits = 1;

		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.WithHitCount(hits)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);
	}

	/// <summary>升级：费用 -1。</summary>
	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
