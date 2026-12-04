using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Powers;

/// 律动：每当你获得 1 层旋律，就对所有敌人造成 Amount 点伤害（只认「获得」，消耗不触发）。
/// 触发时机用官方的 AfterPowerAmountChanged（与 ViciousPower / BlackHolePower 同款）。
public sealed class YachiyoPreludePower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext,
		PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
	{
		await base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);

		if (Owner == null || Owner.Player == null || Amount <= 0m)
			return;

		// 只认「旋律增加」，消耗旋律（amount < 0）不触发。
		// 按**获得的层数**结算：获得 2 层就按 2 倍结算（不是只触发一次）。
		if (power is not YachiyoMelodyPower || power.Owner != Owner || amount <= 0m)
			return;

		await DealDamageToAllEnemies(choiceContext, amount);
	}

	/// <summary>与官方 BlackHolePower.DealDamageToAllEnemies 一致。</summary>
	private async Task DealDamageToAllEnemies(PlayerChoiceContext choiceContext, decimal layersGained)
	{
		Flash();
		// 伤害 = 本能力层数 × 本次获得的旋律层数
		await CreatureCmd.Damage(choiceContext, CombatState.HittableEnemies,
			Amount * layersGained, ValueProp.Unpowered, Owner);
	}
}
