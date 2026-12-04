using MegaCrit.Sts2.Core.Entities.Powers;

namespace Yachiyo.Powers;

/// 碎片强化：本场战斗中，所有「碎片」的伤害 +Amount。
/// 由打出「碎片」本体（带记忆词条）时获得，对之后打出的所有碎片生效（含生成出来的）。
public sealed class YachiyoShardPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	/// <summary>当前所有碎片的额外伤害。</summary>
	public static decimal GetBonus(MegaCrit.Sts2.Core.Entities.Creatures.Creature? creature)
		=> creature?.GetPowerAmount<YachiyoShardPower>() ?? 0;
}
