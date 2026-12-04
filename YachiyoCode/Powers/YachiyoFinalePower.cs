using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace Yachiyo.Powers;

/// 收场：攻击牌消耗协作的方式由「减半」改为「固定消耗 N 层」。
/// <para>
/// 【唯一·不可叠加】：StackType = Single，重复打出只会替换消耗量，不会累加层数。
/// 消耗量存在 <see cref="ConsumeAmount"/> 字段（Single 类型下 Amount 恒为 1，不能用来存数值）。
/// </para>
public sealed class YachiyoFinalePower : YachiyoPower
{
	/// <summary>每张攻击牌的固定消耗层数（基础 2，升级后 1）。</summary>
	public decimal ConsumeAmount { get; private set; } = 2m;

	public void SetConsumeAmount(decimal amount) => ConsumeAmount = amount;

	public override PowerType Type => PowerType.Buff;

	/// <summary>唯一，不可叠加。</summary>
	public override PowerStackType StackType => PowerStackType.Single;

	public override int DisplayAmount => (int)ConsumeAmount;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
		[HoverTipFactory.FromPower<YachiyoCollaborationPower>()];
}
