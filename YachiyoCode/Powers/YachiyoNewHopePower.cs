using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Yachiyo.Powers;

namespace Yachiyo.Powers;

/// 新生的期待：每当你消耗协作时，其他所有玩家获得等量的协作。
public sealed class YachiyoNewHopePower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	/// <summary>有这张能力即可，不叠加层数。</summary>
	public override PowerStackType StackType => PowerStackType.None;

	public override int DisplayAmount => 1;

	/// <summary>由 YachiyoCollaborationPower.Spend 在每次真正扣层后调用。</summary>
	public static async Task Dispatch(PlayerChoiceContext ctx, Creature? owner, decimal spent)
	{
		if (owner?.Player == null || spent <= 0m)
			return;

		// 没有这张能力就不需要分发
		if (owner.GetPower<YachiyoNewHopePower>() == null)
			return;

		if (owner.CombatState is not { } combatState)
			return;

		IEnumerable<Creature> others = combatState.GetTeammatesOf(owner)
			.Where(c => c != null && c.IsAlive && c.IsPlayer && c != owner);

		foreach (Creature ally in others)
		{
			await PowerCmd.Apply<YachiyoCollaborationPower>(ctx, ally, spent, owner, null);
		}
	}
}
