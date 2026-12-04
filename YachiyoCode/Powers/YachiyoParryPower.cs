using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Yachiyo.Powers;

/// 招架（本回合版）：接下来的 N 张攻击牌打出时不消耗【协作】（层数即剩余张数），回合结束自动移除。
public sealed class YachiyoParryPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	/// <summary>本回合限定：自己回合结束时移除。</summary>
	public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
		IEnumerable<Creature> participants)
	{
		await base.AfterSideTurnEnd(choiceContext, side, participants);

		if (Owner == null || side != Owner.Side)
			return;

		await PowerCmd.Remove(this);
	}
}
