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
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Cards.Rare;

/// 过往（稀有 · 2 费 · 攻击）：造成{Damage:diff()}点伤害{CalculatedHits:diff()}次（每2张记忆或残响额外1次）。
/// 升级：伤害 +3。
/// 段数显示参考官方 FlakCannon：用 CalculatedHitCountVar 让卡面实时反映实际次数。
public sealed class YachiyoMemorySurge() : YachiyoCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
	private const string CalculatedHitsKey = "CalculatedHits";

	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(8, ValueProp.Move),
		new CalculationBaseVar(0m),
		new CalculationExtraVar(1m),
		new CalculatedHitCountVar(CalculatedHitsKey)
			.WithMultiplier((CardModel card, Creature? _) => CountMemoryOrEcho(card))
	];

	/// <summary>本次段数 = 1 + 记忆/残响数 / 2（官方公式：Base + Extra × multiplier）。</summary>
	private static decimal CountMemoryOrEcho(CardModel card)
	{
		if (card.Owner?.PlayerCombatState is not { } pcs)
			return 1m;

		int count = 0;
		foreach (CardModel c in pcs.AllCards)
		{
			if (c == null || ReferenceEquals(c, card) || c.HasBeenRemovedFromState)
				continue;
			if (IsMemoryCard(c))
				count++;
		}
		return 1m + count / 2;
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		int hits = (int)((CalculatedVar)DynamicVars[CalculatedHitsKey]).Calculate(cardPlay.Target);

		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.WithHitCount(hits)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);
	}

	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
