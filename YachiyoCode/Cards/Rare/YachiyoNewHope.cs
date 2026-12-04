using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 新生的期待（稀有 · 2 费 · 能力）：每当你消耗协作时，其他所有玩家获得等量的协作。
/// 升级：费用 -1。
public sealed class YachiyoNewHope() : YachiyoCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
	/// <summary>仅多人模式可用：单机时由引擎（IsAllowedInRun）从卡池/奖励中剔除。</summary>
	public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return
		[
			HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
			HoverTipFactory.FromPower<YachiyoNewHopePower>()
		];
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoNewHopePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
	}

	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
