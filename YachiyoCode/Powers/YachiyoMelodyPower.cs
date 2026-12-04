using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Powers;

/// 旋律：跨回合累积，无上限。
public sealed class YachiyoMelodyPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	/// <summary>悬停提示：说明「作战形态下 1 旋律 = 1 协作」。</summary>
	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoBattleFormPower>(),
	];

	// 旋律需要在能力状态栏里一直可见（显示当前层数），不再隐藏。

	/// <summary>永久旋律层数。</summary>
	public static decimal GetAmount(Creature creature)
		=> creature?.GetPowerAmount<YachiyoMelodyPower>() ?? 0m;

	/// <summary>可用旋律总量（只有永久旋律，临时旋律机制已移除）。</summary>
	public static decimal GetTotal(Creature creature) => GetAmount(creature);

	/// <summary>获得永久旋律；按当前形态结算——歌姬额外 +1 层，作战直接转为等量协作。</summary>
	public static async Task Gain(PlayerChoiceContext ctx, Creature creature, decimal amount,
		Creature? source = null, CardModel? cardSource = null)
	{
		if (creature == null || amount <= 0m)
			return;

		// 盛大开演：本场战斗内无法「从其它牌」获得旋律。
		// 只有卡牌来源会被封锁：
		//   · 盛大开演自己（cardSource == this）→ 例外，再打一次仍给旋律
		//   · Power / 遗物来源（cardSource == null，如律动、和声、回忆赠礼）→ 不是「牌」，不受限
		if (YachiyoNoMelodyPower.Has(creature)
			&& cardSource is not null
			&& cardSource is not Cards.Rare.YachiyoGrandOpus)
			return;

		YachiyoFormPower.Form form = YachiyoFormPower.GetForm(creature);

		// 作战形态：获得的旋律全部转为等量协作，不进入旋律池
		if (form == YachiyoFormPower.Form.Battle)
		{
			await PowerCmd.Apply<YachiyoCollaborationPower>(ctx, creature, amount, source ?? creature, cardSource);
			return;
		}

		// 歌姬形态：每次获得旋律额外 +1 层
		if (form == YachiyoFormPower.Form.Song)
			amount += 1m;

		YachiyoMelodyPower? power = creature.GetPower<YachiyoMelodyPower>();
		if (power == null)
			await PowerCmd.Apply<YachiyoMelodyPower>(ctx, creature, amount, source ?? creature, cardSource);
		else
			await PowerCmd.ModifyAmount(ctx, power, amount, source ?? creature, cardSource);

		// 休止：每当你获得旋律，获得格挡
		if (creature.GetPower<YachiyoRestPower>() is { } rest)
			await rest.OnMelodyGained(ctx, creature, amount);

		// 月见八千代的伞：每回合第一次累计获得 3 层旋律 → 抽 1 张牌
		if (creature.Player?.Relics.Any(r => r is Relics.YachiyoAncientUmbrella) == true)
			await Relics.YachiyoAncientUmbrella.NotifyMelodyGained(ctx, creature, amount);
	}

	/// <summary>
	/// 直接加旋律层数，**不做形态换算**（作战形态不转协作、歌姬形态不额外 +1）。
	/// 用于「积蓄 → 等层数旋律」这类要求严格等量的转化。
	/// 仍会遵守盛大开演的封锁，并触发「休止」等获得旋律的钩子。
	/// </summary>
	public static async Task AddRaw(PlayerChoiceContext ctx, Creature creature, decimal amount,
		Creature? source = null, CardModel? cardSource = null)
	{
		if (creature == null || amount <= 0m)
			return;

		if (YachiyoNoMelodyPower.Has(creature))
			return;

		YachiyoMelodyPower? power = creature.GetPower<YachiyoMelodyPower>();
		if (power == null)
			await PowerCmd.Apply<YachiyoMelodyPower>(ctx, creature, amount, source ?? creature, cardSource);
		else
			await PowerCmd.ModifyAmount(ctx, power, amount, source ?? creature, cardSource);

		if (creature.GetPower<YachiyoRestPower>() is { } rest)
			await rest.OnMelodyGained(ctx, creature, amount);

		// 月见八千代的伞：每回合第一次累计获得 3 层旋律 → 抽 1 张牌
		if (creature.Player?.Relics.Any(r => r is Relics.YachiyoAncientUmbrella) == true)
			await Relics.YachiyoAncientUmbrella.NotifyMelodyGained(ctx, creature, amount);
	}

	/// <summary>扣除指定层数：先扣永久旋律，不够再扣临时旋律。</summary>
	public static async Task Lose(PlayerChoiceContext ctx, Creature creature, decimal amount)
	{
		if (creature == null || amount <= 0m)
			return;

		decimal left = amount;
		decimal actual = 0m;

		if (creature.GetPower<YachiyoMelodyPower>() is { } permanent && permanent.Amount > 0)
		{
			decimal take = Math.Min(permanent.Amount, left);
			await PowerCmd.ModifyAmount(ctx, permanent, -take, creature, null);
			left -= take;
			actual += take;
		}

		// 记录本场累计消耗（供「星海」等牌读取）
		if (actual > 0m)
			await PowerCmd.Apply<YachiyoMelodyConsumedPower>(ctx, creature, actual, creature, null);


	}

	/// <summary>消耗全部旋律（永久 + 临时）。</summary>
	public static async Task ConsumeAll(PlayerChoiceContext ctx, Creature creature)
	{
		if (creature == null)
			return;

		decimal total = GetTotal(creature);
		if (total <= 0m)
			return;

		if (creature.GetPower<YachiyoMelodyPower>() is { Amount: > 0 } permanent)
			await PowerCmd.ModifyAmount(ctx, permanent, -permanent.Amount, creature, null);

		// 记录本场累计消耗（供「星海」等牌读取）
		await PowerCmd.Apply<YachiyoMelodyConsumedPower>(ctx, creature, total, creature, null);



		// 福币收纳盒：每消耗 1 层旋律获得 1 枚金币
		if (creature.Player?.Relics.Any(r => r is Relics.YachiyoFujiBox) == true && creature.Player != null)
			await PlayerCmd.GainGold(total * Relics.YachiyoFujiBox.GoldPerLayer, creature.Player);
	}
}
