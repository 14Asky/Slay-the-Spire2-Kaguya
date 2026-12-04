using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Cards.Uncommon;

/// 湮灭（罕见 · 3 费 · 攻击）：对所有敌人造成{Damage:diff()}点伤害。
/// 若自身生命低于50%，会获得本次造成伤害一半的格挡。升级：伤害 +8。
public sealed class YachiyoAnnihilate() : YachiyoCard(3, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(24, ValueProp.Move)];

	/// <summary>自身生命是否低于 50%（严格小于）。</summary>
	private bool IsBelowHalfHp
	{
		get
		{
			Creature? self = Owner?.Creature;
			return self != null && self.CurrentHp * 2 < self.MaxHp;
		}
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		ICombatState? combatState = CombatState ?? Owner.Creature.CombatState;
		if (combatState == null)
			return;

		List<Creature> targets = combatState.HittableEnemies.Where(e => e.IsAlive).ToList();
		if (targets.Count == 0)
			return;

		// 走官方 AttackCommand（有攻击动画/VFX），并通过 Results 拿到实际伤害结算
		AttackCommand cmd = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.TargetingAllOpponents(combatState)
			.Execute(choiceContext);

		decimal totalDealt = cmd.Results
			.SelectMany((List<DamageResult> hit) => hit)
			.Sum((DamageResult r) => (decimal)r.TotalDamage);
		if (totalDealt <= 0m || !IsBelowHalfHp)
			return;

		// 生命低于 50%：获得本次造成伤害一半的格挡
		await CreatureCmd.GainBlock(Owner.Creature, totalDealt / 2m, ValueProp.Move, cardPlay);
	}

	/// <summary>升级：伤害 24 → 32。</summary>
	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(8m);
}
