using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace Yachiyo.Powers;

/// 勤加练习：本场战斗中，新生成的「音符舞」自动为升级版（对玩家不可见）。
public sealed class YachiyoPracticePower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Single;

	protected override bool IsVisibleInternal => false;

	/// <summary>音符舞每段伤害 +Amount（走伤害钩子，与卡面预览一致）。</summary>
	public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props,
		Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
	{
		if (Owner == null || Owner != dealer)
			return 0m;

		if (!props.IsPoweredAttack())
			return 0m;

		if (cardSource is not Cards.Token.YachiyoNoteDance)
			return 0m;

		return Amount;
	}
}
