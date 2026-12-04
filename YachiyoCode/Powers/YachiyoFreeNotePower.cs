using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace Yachiyo.Powers;

/// 梦的旋律：下一张「音符舞」免费打出，用掉即清。
public sealed class YachiyoFreeNotePower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	protected override bool IsVisibleInternal => false;

	public static bool Has(Creature? creature)
		=> creature?.GetPowerAmount<YachiyoFreeNotePower>() > 0m;
}
