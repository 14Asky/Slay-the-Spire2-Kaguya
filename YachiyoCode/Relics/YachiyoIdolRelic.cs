using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Powers;

namespace Yachiyo.Relics;

/// 月见伞（初始遗物）：战斗开始时获得 3 层旋律，并把形态重置为日常形态。
public sealed class YachiyoIdolRelic : YachiyoRelics
{
	public override RelicRarity Rarity => RelicRarity.Starter;

	/// <summary>欧巴洛斯之触：升级为「月见八千代的伞」。BaseLib 的 StarterUpgradePatches 会自动接管。</summary>
	public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<YachiyoAncientUmbrella>();

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoMelodyPower>(),
		HoverTipFactory.FromPower<YachiyoFormPower>(),
	];

	public override async Task BeforeCombatStart()
	{
		await base.BeforeCombatStart();

		if (Owner == null)
			return;

		var ctx = new ThrowingPlayerChoiceContext();
		Creature self = Owner.Creature;

		await PowerCmd.Apply<YachiyoFormPower>(ctx, self, (decimal)(int)YachiyoFormPower.Form.Daily, self, null);

		// 跨形态的「每回合第一次进入」标记需要一个常驻载体，缺了它歌姬首进补音符舞永远不会触发
		await PowerCmd.Apply<YachiyoFormCyclePower>(ctx, self, 1m, self, null);
		await YachiyoMelodyPower.Gain(ctx, self, 3m, self, null);

		Flash();
	}
}
