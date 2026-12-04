using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 溯洄（罕见 · 1 费 · 攻击）：造成{CalculatedDamage:diff()}点伤害。
/// 你在本场战斗中每生成过1张残响，
/// 这张牌就额外造成{ExtraDamage:diff()}点伤害。
/// 升级：基础伤害 +2；每层加成 +1。
public sealed class YachiyoRummage() : YachiyoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
	/// <summary>【记忆】：打出后生成残响复制。</summary>
	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new CalculationBaseVar(6m),
		new ExtraDamageVar(4m),
		new CalculatedDamageVar(ValueProp.Move)
			.WithMultiplier((CardModel card, Creature? _) => YachiyoEchoCountPower.Get(card.Owner?.Creature))
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await DamageCmd.Attack(DynamicVars.CalculatedDamage)
			.FromCard(this, cardPlay)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);
	}

	protected override void OnUpgrade()
	{
		// 升级：基础 6 → 8，每生成 1 张残响的加成 4 → 5
		DynamicVars.CalculationBase.UpgradeValueBy(2m);
		DynamicVars.ExtraDamage.UpgradeValueBy(1m);
	}
}
