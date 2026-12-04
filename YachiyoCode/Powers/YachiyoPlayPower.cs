using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace Yachiyo.Powers;

/// 玩乐：每回合开始时获得 Amount 点能量（= 最大能量上限 +Amount，固定不累积），并退出当前形态。
/// 完全对齐官方「薪火之源」PyrePower 的 ModifyMaxEnergy 写法。
public sealed class YachiyoPlayPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.ForEnergy(this)];

	/// <summary>最大能量上限 +Amount（固定，不随回合递增）。</summary>
	public override decimal ModifyMaxEnergy(Player player, decimal amount)
	{
		if (player != Owner?.Player)
			return amount;

		return amount + Amount;
	}

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);

		Creature? self = Owner;
		if (self == null || player != self.Player || self.CombatState == null)
			return;

		// 退出当前形态（回到日常；已日常则不做改变）
		await YachiyoFormPower.SetForm(choiceContext, self, YachiyoFormPower.Form.Daily, null);
	}
}
