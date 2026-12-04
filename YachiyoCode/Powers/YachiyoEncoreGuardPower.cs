using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Powers;

/// 启奏之护（临时能力）：本回合内，你每**获得 1 次**旋律，就额外获得 Amount 点格挡。
/// 注意是「按次数」结算，不是「按层数」—— 一次获得 3 层旋律也只给一次格挡（与律动的按层完全不同）。
/// 回合结束时自动移除。
public sealed class YachiyoEncoreGuardPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
		[HoverTipFactory.FromPower<YachiyoMelodyPower>()];

	public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext,
		PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
	{
		await base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);

		if (Owner?.Player == null || Amount <= 0m)
			return;

		// 只认「旋律增加」这个事件本身，不关心这次加了几层
		if (power is not YachiyoMelodyPower || power.Owner != Owner || amount <= 0m)
			return;

		Flash();
		await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Move, null);
	}

	/// <summary>自己的回合结束 → 移除自己（本回合有效）。</summary>
	public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
		IEnumerable<Creature> participants)
	{
		await base.AfterSideTurnEnd(choiceContext, side, participants);

		if (Owner == null || side != Owner.Side)
			return;

		await PowerCmd.Remove(this);
	}
}
