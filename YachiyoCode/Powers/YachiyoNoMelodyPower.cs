using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace Yachiyo.Powers;

/// 盛大开演的后遗症：本场战斗内无法再获得旋律（内部标记，不可见）。
public sealed class YachiyoNoMelodyPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Single;

	protected override bool IsVisibleInternal => false;

	public static bool Has(Creature? creature)
		=> creature?.GetPower<YachiyoNoMelodyPower>() != null;
}
