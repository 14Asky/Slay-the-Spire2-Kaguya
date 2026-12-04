using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Cards.Uncommon;

/// 指指点点（罕见 · 2 费 · 技能）：所有玩家获得1张升级后的指点。
/// 升级：费用 -1。
public sealed class YachiyoPointing() : YachiyoCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	/// <summary>仅多人模式可用：单机时由引擎（IsAllowedInRun）从卡池/奖励中剔除。</summary>
	public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

	private const string CountKey = "Count";

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return [HoverTipFactory.FromCard<Common.YachiyoGuide>()];
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(CountKey, 1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (CombatState is not { } combatState)
			return;

		int count = (int)DynamicVars[CountKey].BaseValue;

		IEnumerable<Creature> allies = combatState.GetTeammatesOf(Owner.Creature)
			.Where(c => c != null && c.IsAlive && c.IsPlayer);

		foreach (Creature ally in allies)
		{
			for (int i = 0; i < count; i++)
			{
				CardModel? guide = combatState.CreateCard<Common.YachiyoGuide>(ally.Player);
				if (guide == null)
					continue;

				CardCmd.Upgrade(guide);
				await CardPileCmd.AddGeneratedCardToCombat(guide, PileType.Hand, ally.Player, CardPilePosition.Top);
			}
		}
	}

	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
