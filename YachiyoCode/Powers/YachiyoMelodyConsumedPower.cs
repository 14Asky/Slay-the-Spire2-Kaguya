using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace Yachiyo.Powers;

/// <summary>
/// 本场战斗中累计消耗的【旋律】层数（隐藏计数器，不显示在 buff 栏）。
/// 供「星海」等牌读取：每累计 3 层，伤害 +1。
/// </summary>
public sealed class YachiyoMelodyConsumedPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	/// <summary>不显示在 buff 栏。</summary>
	protected override bool IsVisibleInternal => false;

	public override int DisplayAmount => (int)Amount;

	/// <summary>读取某生物本场累计消耗的旋律层数。</summary>
	public static decimal GetTotal(Creature? creature)
		=> creature?.GetPower<YachiyoMelodyConsumedPower>()?.Amount ?? 0m;
}
