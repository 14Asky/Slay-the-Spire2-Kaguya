using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Yachiyo.Powers;

/// 月读领域：每回合开始时获得 Amount 层旋律与 Amount 层协作。
public sealed class YachiyoTsukuyomiFieldPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);

		if (Owner?.Player == null || player != Owner.Player || Amount <= 0m)
			return;

		await YachiyoMelodyPower.Gain(choiceContext, Owner, Amount, Owner, null);
		await MegaCrit.Sts2.Core.Commands.PowerCmd.Apply<YachiyoCollaborationPower>(
			choiceContext, Owner, Amount, Owner, null);
	}
}
