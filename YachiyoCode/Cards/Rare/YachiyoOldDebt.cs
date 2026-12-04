using Yachiyo.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Cards.Rare;

/// 讲述（稀有 · 3 费 · 攻击）：对所有敌人造成{Damage:diff()}点伤害，选择消耗堆中{PickCount:diff()}张牌使其返回抽牌堆。
/// 消耗堆每有1张牌，此牌耗能减少1。升级：伤害 21→30，选牌 1→2。
public sealed class YachiyoOldDebt() : YachiyoCard(6, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
	private const string PickKey = "PickCount";

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(32, ValueProp.Move),
		new DynamicVar(PickKey, 1m)
	];

	/// <summary>
	/// 手牌中每有 1 张「原始费用」不同的牌，本牌耗能减少 1（重复费用的牌不叠加）。
	///
	/// 只读 <see cref="CostModifiers.None"/>（<b>原始费用</b>），不读减费后的实际费用 ——
	/// 这样既符合「按原始费用计算」的规则，也不会在读取自身时触发本方法递归。
	/// </summary>
	public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
	{
		modifiedCost = originalCost;

		if (!ReferenceEquals(card, this) || Owner == null)
			return false;

		int distinctCosts = PileType.Hand.GetPile(Owner).Cards
			.Select(c => c.EnergyCost.GetWithModifiers(CostModifiers.None))        // 原始费用（含本牌 6 费）
			.Distinct()
			.Count();

		if (distinctCosts <= 0)
			return false;

		modifiedCost = Math.Max(0m, originalCost - distinctCosts);
		return true;
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (Owner.Creature.CombatState is not { } combatState)
			return;

		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.TargetingAllOpponents(combatState)
			.Execute(choiceContext);

		// 一次性选 2 张（不足就选现有的）
		List<CardModel> picked = (await CardSelectCmd.FromCombatPile(
			choiceContext,
			PileType.Exhaust.GetPile(Owner),
			Owner,
			new CardSelectorPrefs(SelectionScreenPrompt,
				Math.Min((int)DynamicVars[PickKey].BaseValue,
					PileType.Exhaust.GetPile(Owner).Cards.Count)))).ToList();

		if (picked.Count > 0)
			await CardPileCmd.Add(picked.AsEnumerable().Reverse(), PileType.Draw, CardPilePosition.Top, null, false);
	}

	/// <summary>升级：只加伤害 32 → 45（返回张数不变，仍为 1 张）。</summary>
	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(13m);
}
