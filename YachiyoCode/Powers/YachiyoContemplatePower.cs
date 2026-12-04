using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Powers;

/// 沉思：回合结束时，若你拥有旋律，获得此层数点格挡。
public sealed class YachiyoContemplatePower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
		[HoverTipFactory.FromPower<YachiyoMelodyPower>()];

	public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext,
		CombatSide side, IEnumerable<Creature> participants)
	{
		await base.AfterSideTurnEnd(choiceContext, side, participants);

		if (Owner == null || Owner.Player == null || side != CombatSide.Player || Amount <= 0m)
			return;

		// 旋律、协作各算一份：只有一种 → 1 倍格挡；两种都有 → 2 倍格挡
		bool hasMelody = YachiyoMelodyPower.GetTotal(Owner) > 0m;
		bool hasCollab = Owner.GetPowerAmount<YachiyoCollaborationPower>() > 0m;
		int kinds = (hasMelody ? 1 : 0) + (hasCollab ? 1 : 0);
		if (kinds == 0)
			return;

		Flash();
		await CreatureCmd.GainBlock(Owner, Amount * kinds, ValueProp.Move, null);
	}
}
