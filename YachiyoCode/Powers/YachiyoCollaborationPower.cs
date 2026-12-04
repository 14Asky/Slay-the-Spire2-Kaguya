using System.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Powers;

/// 协作：攻击牌造成伤害时加上此层数；每打出一张攻击牌后层数减半（回合结束不再减半）。
public sealed class YachiyoCollaborationPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	/// <summary>新回合开始：清零「本回合消耗量」。</summary>
	public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants,
		ICombatState combatState)
	{
		// 只在自己的回合开始重置（多人模式下不被队友的回合清掉）
		if (Owner != null && side == Owner.Side)
			SpentThisTurn = 0m;
		return Task.CompletedTask;
	}

	public override int DisplayAmount => (int)Amount;

	/// <summary>本回合已被消耗的协作总量（收场等卡读取）。</summary>
	public decimal SpentThisTurn { get; private set; }

	/// <summary>记录一次消耗；负 delta 表示减少。</summary>
	public void RecordSpent(decimal amount)
	{
		if (amount > 0m) SpentThisTurn += amount;
	}

	public static decimal GetSpentThisTurn(Creature? creature)
		=> creature?.GetPower<YachiyoCollaborationPower>()?.SpentThisTurn ?? 0m;

	/// <summary>
	/// 加伤：完全对齐官方「力量」的判定 —— 只看「是不是自己造成的、是不是可加成的攻击伤害」。
	/// 不强制要求 cardSource 是攻击牌：
	///   · `CreatureCmd.Damage` 这类直接伤害没有 CardModel 来源（cardSource 为 null），
	///     按老写法会被直接判 0，导致鱼涌/心动/清唱这类多段牌完全吃不到协作。
	///   · 有来源时仍要求是攻击牌，避免技能牌误吃加成。
	/// </summary>
	public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props,
		Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
	{
		if (Owner == null || Owner != dealer)
			return 0m;

		if (!props.IsPoweredAttack())
			return 0m;

		if (cardSource is { } source && source.Type != CardType.Attack)
			return 0m;

		return Amount;
	}

	/// <summary>本张牌刚刚把旋律转成协作（进入作战形态），不要再立刻减半它。</summary>
	private CardModel? _justConvertedBy;

	public void MarkJustConverted(CardModel? card) => _justConvertedBy = card;

	/// <summary>
	/// 整张攻击牌结算完，层数才减半。
	/// 用 AfterCardPlayed 而不是 AfterAttack：后者每段伤害都会触发，
	/// 会让多段牌（鲤游等）只有第一段吃满协作。
	/// </summary>
	public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayed(choiceContext, cardPlay);

		Creature? self = Owner;
		if (self?.Player == null || cardPlay.Player != self.Player)
			return;

		if (cardPlay.Card.Type != CardType.Attack)
			return;

		// 伞切这类「打出时进入作战形态」的牌：转出来的协作不该被它自己吃掉
		if (_justConvertedBy != null && ReferenceEquals(cardPlay.Card, _justConvertedBy))
		{
			_justConvertedBy = null;
			return;
		}

		// 飞扑这类「本牌不消耗协作」的牌：跳过减半，但协作的伤害加成仍然生效
		//（加成走 ModifyDamageAdditive，与这里无关）
		if (cardPlay.Card is Cards.YachiyoCard { SkipsCollaborationSpend: true })
			return;

		// 「伞舞」：本回合内攻击牌完全不消耗协作
		if (self.GetPower<YachiyoFreeAttackPower>() != null)
			return;

		// 「招架」：本回合内接下来的 N 张攻击牌不消耗协作（每张扣 1 次抵消）
		if (self.GetPower<YachiyoParryPower>() is { Amount: > 0 } parry)
		{
			await PowerCmd.ModifyAmount(choiceContext, parry, -1m, self, cardPlay.Card);
			return;
		}

		// 「收场」：改为固定消耗 Amount 层（不足则扣光）。Amount：基础 2，升级后 1
		if (self.GetPower<YachiyoFinalePower>() is { ConsumeAmount: > 0 } finale)
			await ConsumeFixed(choiceContext, finale.ConsumeAmount);
		else
			await Halve(choiceContext);
	}


	/// <summary>
	/// 统一扣层入口：扣层 + 记录 + 广播「新生的期待」。
	/// 所有消耗协作的地方（减半 / 收场 / 晶化）都必须走这里，否则能力牌收不到通知。
	/// </summary>
	public static async Task<decimal> Spend(PlayerChoiceContext ctx, Creature? creature, decimal amount)
	{
		if (creature == null || amount <= 0m)
			return 0m;

		YachiyoCollaborationPower? power = creature.GetPower<YachiyoCollaborationPower>();
		if (power == null)
			return 0m;

		decimal take = Math.Min(power.Amount, amount);
		if (take <= 0m)
			return 0m;

		power.RecordSpent(take);
		await PowerCmd.ModifyAmount(ctx, power, -take, creature, null);

		// 新生的期待：其他玩家获得等量协作
		await YachiyoNewHopePower.Dispatch(ctx, creature, take);

		// 福币收纳盒：每消耗 1 层协作获得 1 枚金币
		if (creature.Player?.Relics.Any(r => r is Relics.YachiyoFujiBox) == true && creature.Player != null)
			await PlayerCmd.GainGold(take * Relics.YachiyoFujiBox.GoldPerLayer, creature.Player);

		// 护符：每消耗一次协作，获得 2 点格挡
		if (creature.Player?.Relics.Any(r => r is Relics.YachiyoMoonlightCharm) == true)
			await CreatureCmd.GainBlock(creature, Relics.YachiyoMoonlightCharm.BlockPerSpend, ValueProp.Move, null);

		return take;
	}

	/// <summary>固定扣层（收场）。扣到 0 时能力自动消失。</summary>
	private async Task ConsumeFixed(PlayerChoiceContext choiceContext, decimal layers)
	{
		Creature? self = Owner;
		if (self == null)
			return;
		await Spend(choiceContext, self, layers);
	}

	/// <summary>向下取整减半；减到 0 时能力自动消失。</summary>
	private async Task Halve(PlayerChoiceContext choiceContext)
	{
		Creature? self = Owner;
		if (self == null || Amount <= 0)
			return;

		int half = Amount / 2;          // 保留量
		await Spend(choiceContext, self, Amount - half);   // 消耗量
	}
}
