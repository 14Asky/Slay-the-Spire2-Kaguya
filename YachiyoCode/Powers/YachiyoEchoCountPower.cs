using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace Yachiyo.Powers;

/// 残响计数：本场战斗中已生成的残响总数（只给「翻弄」读取，对玩家不可见）。
public sealed class YachiyoEchoCountPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	protected override bool IsVisibleInternal => false;

	public static decimal Get(Creature? creature)
		=> creature?.GetPowerAmount<YachiyoEchoCountPower>() ?? 0m;
}
