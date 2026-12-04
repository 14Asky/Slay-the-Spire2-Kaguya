using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 揭幕（稀有 · 0 费 · 攻击）：本牌视为任意类型的牌。手牌中只有同一种类型时才能打出。
/// 获得{YachiyoMelodyPower:diff()}层{旋律}，并对所有敌人造成{Damage:diff()}点伤害。额外执行等同于手牌数量的次数。
/// 升级：伤害 5 → 8。
public sealed class YachiyoLikeSmoke() : YachiyoCard(0, CardType.Attack, CardRarity.Rare, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new PowerVar<YachiyoMelodyPower>(1m),
		new DamageVar(5, ValueProp.Move)
	];

	/// <summary>
	/// 手牌里除本牌外只剩一种类型时才能打出。
	/// 本牌自己「视为任意类型」，不参与类型判断 —— 5 张诅咒 + 本牌 = 可打出。
	/// </summary>
	protected override bool IsPlayable
	{
		get
		{
			if (Owner == null)
				return true;

			// 排除**所有揭幕**（它们都「视为任意类型」，不参与类型判断），
			// 不能只排除自己这一张 —— 否则手里还有别的揭幕时会互相卡住。
			List<CardModel> others = PileType.Hand.GetPile(Owner).Cards
				.Where(c => c is not YachiyoLikeSmoke)
				.ToList();

			if (others.Count <= 1)
				return true;

			return others.Select(c => c.Type).Distinct().Count() == 1;
		}
	}

	/// <summary>金光 = 当前手牌满足打出条件。</summary>
	protected override bool ShouldGlowGoldInternal => IsPlayable;

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 基础 1 次 + 额外执行「剩余手牌数」次
		// （本牌已在 Play 区，所以这里读到的就是剩下的手牌数）
		int times = 1 + PileType.Hand.GetPile(Owner).Cards.Count;

		decimal melody = DynamicVars[nameof(YachiyoMelodyPower)].BaseValue;
		decimal damage = DynamicVars.Damage.BaseValue;

		if (CombatState is not { } combatState)
			return;

		for (int i = 0; i < times; i++)
		{
			await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature, melody, Owner.Creature, this);

			await DamageCmd.Attack(damage)
				.FromCard(this, cardPlay)
				.TargetingAllOpponents(combatState)
				.Execute(choiceContext);
		}
	}

	/// <summary>升级：伤害 5 → 8。</summary>
	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
