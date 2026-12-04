using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 收场（稀有 · 2 费 · 能力）：攻击牌消耗协作的方式由「减半」改为「固定消耗2层」。
/// 升级：费用 -1。
public sealed class YachiyoAllIn() : YachiyoCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
			HoverTipFactory.FromPower<YachiyoFinalePower>()
		};
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 固定消耗层数：基础 2，升级后 1
		decimal perAttack = IsUpgraded ? 1m : 2m;

		// 唯一，不可叠加：重复打出只替换数值
		if (Owner.Creature.GetPower<YachiyoFinalePower>() is { } existing)
			await PowerCmd.Remove(existing);

		await PowerCmd.Apply<YachiyoFinalePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

		if (Owner.Creature.GetPower<YachiyoFinalePower>() is { } finale)
			finale.SetConsumeAmount(perAttack);
	}

	/// <summary>升级：每张攻击牌的固定消耗量 2 → 1（费用仍为 1）。</summary>
	protected override void OnUpgrade()
	{
		// 数值在 OnPlay 里按 IsUpgraded 决定，这里无需改动变量
	}
}
