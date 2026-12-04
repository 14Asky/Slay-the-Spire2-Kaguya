using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 星海（稀有 · 2 费 · 攻击）：对所有敌人造成{Damage:diff()}点伤害3次。
/// 本场战斗中每消耗 3 层{旋律}，这张牌的伤害增加 1。升级：费用 -1。
public sealed class YachiyoStarSea() : YachiyoCard(2, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
	private const string DmgKey = "CalculatedDamage";

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) =>
			Math.Floor(YachiyoMelodyConsumedPower.GetTotal(card.Owner?.Creature) / 3m)),
		new CalculationBaseVar(5m),
		// CalculatedDamageVar 固定读取 ExtraDamageVar，不能用 CalculationExtraVar（会 KeyNotFound）。
		new ExtraDamageVar(1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (Owner.Creature.CombatState is not { } combatState)
			return;

		int damage = (int)((CalculatedVar)DynamicVars[DmgKey]).Calculate(cardPlay.Target);

		await DamageCmd.Attack(damage)
			.FromCard(this, cardPlay)
			.TargetingAllOpponents(combatState)
			.WithHitCount(3)
			.Execute(choiceContext);
	}

	/// <summary>升级：费用 -1。</summary>
	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
