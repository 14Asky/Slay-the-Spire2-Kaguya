using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 援助（罕见 · 1 费 · 技能）：给予另一名玩家{YachiyoCollaborationPower:diff()}层协作。
/// 升级：协作 +3。
public sealed class YachiyoAssist() : YachiyoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly)
{
	/// <summary>仅多人模式可用：单机时由引擎（IsAllowedInRun）从卡池/奖励中剔除。</summary>
	public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return [HoverTipFactory.FromPower<YachiyoCollaborationPower>()];
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
		[new PowerVar<YachiyoCollaborationPower>(5m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (cardPlay.Target is not { } target || target == Owner.Creature)
			return;

		await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, target,
			DynamicVars[nameof(YachiyoCollaborationPower)].BaseValue, Owner.Creature, this);
	}

	protected override void OnUpgrade() => DynamicVars[nameof(YachiyoCollaborationPower)].UpgradeValueBy(3m);
}
