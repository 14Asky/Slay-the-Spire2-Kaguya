using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace Yachiyo.Cards.Uncommon;

/// 共同演出（罕见 · 3 费 · 技能）：获得{Energy:energyIcons()}。打出后本牌获得的能量增加1，并传递给随机一名队友。
/// 升级：能量 +1。
public sealed class YachiyoDuet() : YachiyoCard(3, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	/// <summary>仅多人模式可用：单机时由引擎（IsAllowedInRun）从卡池/奖励中剔除。</summary>
	public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

	/// <summary>基础能量（升级增量另由 UpgradeValueBy 处理，不混进这里）。</summary>
	private const int BaseEnergy = 1;

	/// <summary>本场战斗内已打出的次数（每次 +1 能量）。</summary>
	/// <summary>⚠ 联机注意：这是卡牌实例上的本地状态。引擎会同步卡牌本体，但若某端漏同步，
	/// 这里可能产生分歧；只影响显示/执行流程，不参与伤害结算。</summary>
	private int _playsThisCombat;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(BaseEnergy)];

	/// <summary>
	/// 把「基础值 + 升级增量 + 本场累计」写回 DynamicVar。
	/// 注意：`DynamicVar.UpgradeValueBy` 改的就是 BaseValue，
	/// 所以升级增量必须在这里手动算进去，否则每次 Sync 都会把升级值抹掉。
	/// </summary>
	private void SyncEnergyVar()
		=> DynamicVars.Energy.BaseValue = BaseEnergy + (IsUpgraded ? 1 : 0) + _playsThisCombat;

	/// <summary>战斗开始清零（不依赖上一场是否正常结束）。</summary>
	public override Task BeforeCombatStart()
	{
		_playsThisCombat = 0;
		SyncEnergyVar();
		return Task.CompletedTask;
	}

	/// <summary>战斗结束清零（与 BeforeCombatStart 双保险）。</summary>
	public override Task AfterCombatEnd(CombatRoom room)
	{
		_playsThisCombat = 0;
		SyncEnergyVar();
		return Task.CompletedTask;
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);

		// 打出后本牌在本场战斗中获得的能量 +1
		_playsThisCombat++;
		SyncEnergyVar();
	}

	/// <summary>打出后交给随机一名队友：弃牌堆 → 那位队友的抽牌堆随机位置。</summary>
	protected override CardLocation GetResultLocationForCardPlay()
	{
		CardLocation loc = base.GetResultLocationForCardPlay();
		if (CombatState == null)
			return loc;

		List<Creature> teammates = CombatState.GetTeammatesOf(Owner.Creature)
			.Where(c => c != null && c.IsAlive && c.IsPlayer && c.Player != Owner)
			.ToList();

		if (teammates.Count == 0)
			return loc;

		loc.player = Owner.RunState.Rng.CombatTargets.NextItem(teammates).Player;
		if (loc.pileType == PileType.Discard)
		{
			loc.pileType = PileType.Draw;
			loc.position = CardPilePosition.Random;
		}
		return loc;
	}

	/// <summary>升级：基础能量 +1（由 SyncEnergyVar 统一写入，不再用 UpgradeValueBy）。</summary>
	protected override void OnUpgrade() => SyncEnergyVar();

	/// <summary>「本场战斗中」限定：战斗结束把能量基础值还原（升级增量 +1 不受影响）。</summary>
}
