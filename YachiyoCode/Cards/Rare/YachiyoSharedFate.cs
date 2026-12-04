using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 晶化（稀有 · 1 费 · 攻击）：造成{CalculatedDamage:diff()}点伤害。此牌受到协作加成为正常的{Multiplier:diff()}倍。
/// 升级：基础伤害 10 → 12；倍率 4 → 5。
public sealed class YachiyoSharedFate() : YachiyoCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
	private const string MultiplierKey = "Multiplier";

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[] { HoverTipFactory.FromPower<YachiyoCollaborationPower>() };
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new CalculationBaseVar(10m),
		new ExtraDamageVar(1m),
		new DynamicVar(MultiplierKey, 4m),
		new CalculatedDamageVar(ValueProp.Move)
			.WithMultiplier((CardModel card, Creature? _) =>
				(card.Owner?.Creature?.GetPowerAmount<YachiyoCollaborationPower>() ?? 0m) * (DynamicMultiplier(card) - 1m))
	];

	/// <summary>协作加成倍率（1 倍基础上额外算 (mult-1) 份）。</summary>
	private static decimal DynamicMultiplier(CardModel card)
		=> (card as YachiyoSharedFate)?.DynamicVars[MultiplierKey].BaseValue ?? 2m;

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await DamageCmd.Attack(DynamicVars.CalculatedDamage)
			.FromCard(this, cardPlay)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);
	}

	protected override void OnUpgrade()
	{
		DynamicVars.CalculationBase.UpgradeValueBy(2m);   // 10 → 12
		DynamicVars[MultiplierKey].UpgradeValueBy(1m);    // 4 → 5
	}
}
