using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 衔接（罕见 · X 费 · 攻击）：随机造成{Damage:diff()}点伤害{Hits:diff()}次。
/// 本回合每打出过1张攻击牌，此牌伤害增加1（本牌自身不计入）。
/// 升级：次数 X+1。
public sealed class YachiyoChain() : YachiyoCard(-1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
	protected override bool HasEnergyCostX => true;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		ICombatState? combatState = CombatState ?? Owner.Creature.CombatState;
		if (combatState == null)
			return;

		int hits = ResolveEnergyXValue();
		if (IsUpgraded)
			hits++;

		if (hits <= 0)
			return;

		// 本回合已打出的攻击牌数（本牌此时还没进入战斗历史，所以天然不含自己）
		int attacks = CombatManager.Instance.History.CardPlaysFinished
			.Count((CardPlayFinishedEntry e) => e.HappenedThisTurn(combatState)
											 && e.CardPlay.Card.Type == CardType.Attack
											 && e.CardPlay.Player == Owner);

		decimal damage = DynamicVars.Damage.BaseValue + attacks;

		await DamageCmd.Attack(damage)
			.FromCard(this, cardPlay)
			.WithHitCount(hits)
			.TargetingRandomOpponents(combatState)
			.Execute(choiceContext);
	}
}
