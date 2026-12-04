using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Token;

/// 音符舞（衍生 · 2 费 · 攻击）：
/// 造成 8 点伤害 1 次；每拥有 3 层旋律额外造成 1 次（最多共 8 次）；
/// 超过命中上限（8 次 = 21 层旋律）后，每多 3 层旋律，本牌每段伤害 +1。
/// 打出后消耗所有旋律。升级：费用 -1。
/// <para>
/// 例：30 层旋律 → 命中 1 + 7（封顶 8 次），溢出 30 − 21 = 9 层 → 每段 8 + 3 点，共 11 × 8 点。
/// </para>
[Pool(typeof(TokenCardPool))]
public sealed class YachiyoNoteDance() : YachiyoCard(2, CardType.Attack, CardRarity.Token, TargetType.RandomEnemy)
{
	private const string HitsKey = "Hits";
	private const string TotalDamageKey = "TotalDamage";

	/// <summary>每段基础伤害。</summary>
	private const decimal BaseDamage = 8m;

	/// <summary>每多少层旋律换 1 次额外命中。</summary>
	private const decimal MelodyPerHit = 3m;

	/// <summary>命中次数上限（含基础那 1 次）。</summary>
	private const int MaxHits = 8;

	/// <summary>打满命中上限所占用的旋律：基础那 1 次不消耗旋律，(8 − 1) × 3 = 21。</summary>
	private const decimal MelodyAtHitCap = (MaxHits - 1) * MelodyPerHit;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromPower<YachiyoPracticePower>()
		};
	}

	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		// 每段伤害 = 8 + 溢出层数 / 3（走完整伤害管线：力量 / 虚弱 / 缩小 / 活力 / 协作 全部生效）
		new CalculatedDamageVar(ValueProp.Move)
			.WithMultiplier((CardModel card, Creature? _) => OverflowBonus(MelodyOf(card))),
		new CalculationBaseVar(BaseDamage),
		// CalculatedDamageVar 内部固定读取 ExtraDamageVar（GetExtraVar → DynamicVars.ExtraDamage），
		// 缺了会在卡牌预览时抛 KeyNotFoundException；这里 1 点即「每层溢出 +1 点」。
		new ExtraDamageVar(1m),
		new HitsVar(),
		new TotalDamageVar()
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		Creature self = Owner.Creature;

		// 梦的旋律：用掉一次免费标记
		if (self.GetPower<YachiyoFreeNotePower>() is { } freeNote)
			await PowerCmd.Remove(freeNote);

		int hits = HitCount(MelodyOf(this));
		if (hits <= 0)
			return;

		// 用 CalculatedDamageVar 重载：引擎会走完整伤害管线
		// （力量 / 虚弱 / 缩小 / 活力 / 音律 / 协作 都在 ModifyDamage 钩子里生效）
		await DamageCmd.Attack(DynamicVars.CalculatedDamage)
			.FromCard(this, cardPlay)
			.TargetingRandomOpponents(self.CombatState!, allowDuplicates: true)
			.WithHitCount(hits)
			.Execute(choiceContext);

		await YachiyoMelodyPower.ConsumeAll(choiceContext, self);
	}

	/// <summary>梦的旋律：本牌费用为 0（用掉即清，由 OnPlay 里的 consume 逻辑处理）。</summary>
	public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
	{
		modifiedCost = originalCost;

		if (!ReferenceEquals(card, this))
			return false;

		if (!YachiyoFreeNotePower.Has(Owner?.Creature))
			return false;

		modifiedCost = 0m;
		return true;
	}

	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

	// ------------------------------------------------------------------
	// 旋律 → 命中数 / 每段加伤的换算
	// ------------------------------------------------------------------

	/// <summary>
	/// 命中次数：1 + floor(旋律 / 3)，封顶 8 次。
	/// </summary>
	private static int HitCount(decimal melody)
	{
		int extra = (int)Math.Floor(melody / MelodyPerHit);
		return Math.Min(MaxHits, 1 + Math.Max(0, extra));
	}

	/// <summary>
	/// 超出命中上限的溢出旋律换算成每段伤害加成：每 3 层 +1。
	/// 例：30 层 → (30 − 21) / 3 = 3。
	/// </summary>
	private static decimal OverflowBonus(decimal melody)
	{
		decimal overflow = melody - MelodyAtHitCap;
		return overflow <= 0m ? 0m : Math.Floor(overflow / MelodyPerHit);
	}

	/// <summary>
	/// 读取卡主当前旋律。卡池 / 奖励预览用的是 canonical 模型（没有 Owner），
	/// 访问 Owner 可能抛异常，这里统一按 0 处理，避免预览报错。
	/// </summary>
	private static decimal MelodyOf(CardModel? card)
	{
		try
		{
			return YachiyoMelodyPower.GetTotal(card?.Owner?.Creature);
		}
		catch
		{
			return 0m;
		}
	}

	/// <summary>卡面显示命中次数。</summary>
	private sealed class HitsVar() : DynamicVar(HitsKey, 1m)
	{
		public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
		{
			base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);
			PreviewValue = HitCount(MelodyOf(card));
		}
	}

	/// <summary>
	/// 卡面显示总伤害 = floor(每段已修正伤害) × 命中次数。
	/// 必须读 CalculatedDamage.PreviewValue（含力量 / 虚弱 / 缩小 / 活力 / 音律 / 协作），
	/// 且每段伤害在结算时向下取整（AttackCommand 的 floor 逻辑）。
	/// </summary>
	private sealed class TotalDamageVar() : DynamicVar(TotalDamageKey, BaseDamage)
	{
		public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
		{
			base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);

			decimal perHit = card.DynamicVars.TryGetValue("CalculatedDamage", out DynamicVar? cd)
				? cd.PreviewValue
				: BaseDamage;

			decimal floored = Math.Floor(perHit);
			PreviewValue = floored * HitCount(MelodyOf(card));
		}
	}
}
