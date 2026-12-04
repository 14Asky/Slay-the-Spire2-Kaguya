using MegaCrit.Sts2.Core.Entities.Powers;

namespace Yachiyo.Powers;

/// 幻梦：当你打出记忆牌时，它生成的复制费用 −1。
public sealed class YachiyoIllusionPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override PowerInstanceType InstanceType => PowerInstanceType.None;

	public override bool AllowNegative => false;

	public override int DisplayAmount => (int)Amount;
}
