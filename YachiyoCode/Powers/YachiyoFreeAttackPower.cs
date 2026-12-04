using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Yachiyo.Powers;

/// 伞舞：本回合内你的攻击牌不消耗【协作】；回合结束时把【协作】减半，然后自移除。
public sealed class YachiyoFreeAttackPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Single;

	public override int DisplayAmount => 0;

	/// <summary>玩家回合结束时：协作减半，然后移除（本回合限定）。</summary>
	public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
		IEnumerable<Creature> participants)
	{
		await base.AfterSideTurnEnd(choiceContext, side, participants);

		if (Owner == null || side != Owner.Side)
			return;

		// 本回合攻击没有消耗协作，留到回合结束统一减半
		decimal amount = Owner.GetPowerAmount<YachiyoCollaborationPower>();
		if (amount > 0m)
			await YachiyoCollaborationPower.Spend(choiceContext, Owner, Math.Floor(amount / 2m));

		await PowerCmd.Remove(this);
	}
}
