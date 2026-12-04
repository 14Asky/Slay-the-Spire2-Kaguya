using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Cards.Rare;

/// 重逢（稀有 · 3 费 · 攻击）：造成 1 点伤害。
/// 本场战斗中你每获得过 1 层正面效果，此牌就额外造成 1 点伤害。升级：费用 −1。
///
/// 伤害算法对齐官方「谋杀 Murder」：CalculationBase + Extra × Multiplier。
/// Multiplier 走战斗历史 PowerReceivedEntry，统计「获得（Amount>0）」的 Buff 层数总和，
/// 而不是计算身上当前拥有的层数 —— 旋律转协作、效果被消耗掉也照样计入。
public sealed class YachiyoAccent() : YachiyoCard(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new CalculationBaseVar(1m),
		new ExtraDamageVar(1m),
		new CalculatedDamageVar(ValueProp.Move)
			.WithMultiplier((CardModel card, Creature? _) => CountBuffsGained(card.Owner?.Creature))
	];

	/// <summary>本场战斗中该玩家「获得」过的正面效果层数总和。</summary>
	private static decimal CountBuffsGained(Creature? owner)
	{
		if (owner == null)
			return 0m;

		return CombatManager.Instance.History.Entries
			.OfType<PowerReceivedEntry>()
			.Where(e => e.Actor == owner
					 && e.Amount > 0m
					 && e.Power.Type == PowerType.Buff)
			.Sum(e => e.Amount);
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await DamageCmd.Attack(DynamicVars.CalculatedDamage)
			.FromCard(this, cardPlay)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);
	}

	/// <summary>升级：费用 −1。</summary>
	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
