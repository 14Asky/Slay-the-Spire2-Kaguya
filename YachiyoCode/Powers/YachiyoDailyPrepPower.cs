using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Yachiyo.Powers;

/// 辛苦了：每回合开始时和结束时，若处于日常形态，获得 Amount 层积蓄。
/// 积蓄会在进入歌姬 / 作战形态时转化为等层数的旋律 / 协作。
public sealed class YachiyoDailyPrepPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override PowerInstanceType InstanceType => PowerInstanceType.None;

	public override bool AllowNegative => false;

	public override int DisplayAmount => (int)Amount;

	/// <summary>只有日常形态下才给积蓄。</summary>
	private async Task TryGain(PlayerChoiceContext choiceContext)
	{
		Creature? self = Owner;
		if (self?.Player == null)
			return;

		if (YachiyoFormPower.GetForm(self) != YachiyoFormPower.Form.Daily)
			return;

		await YachiyoSavingsPower.Gain(choiceContext, self, Amount);
	}

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);

		if (Owner == null || player != Owner.Player)
			return;

		await TryGain(choiceContext);
	}

	public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
		IEnumerable<Creature> participants)
	{
		await base.AfterSideTurnEnd(choiceContext, side, participants);

		if (Owner == null || side != Owner.Side)
			return;

		await TryGain(choiceContext);
	}
}
