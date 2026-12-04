using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Powers;

/// 八千代的形态调度。
/// 三个形态是**三个独立的 buff**（日常 = 本类，歌姬 = <see cref="YachiyoSongFormPower"/>，
/// 作战 = <see cref="YachiyoBattleFormPower"/>），互斥且唯一：切换时先移除旧的再挂新的。
/// 本类同时提供 <see cref="Form"/> 枚举与静态工具方法。
public sealed class YachiyoFormPower : YachiyoPower
{
	public enum Form
	{
		/// <summary>日常形态：无效果，初始状态。</summary>
		Daily = 1,

		/// <summary>歌姬形态。</summary>
		Song = 2,

		/// <summary>作战形态。</summary>
		Battle = 3
	}

	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Single;

	public override int DisplayAmount => 0;

	/// <summary>读取当前形态：三个形态 buff 互斥，谁在就是谁。</summary>
	public static Form GetForm(Creature? creature)
	{
		if (creature == null)
			return Form.Daily;

		if (creature.GetPower<YachiyoSongFormPower>() != null)
			return Form.Song;

		if (creature.GetPower<YachiyoBattleFormPower>() != null)
			return Form.Battle;

		return Form.Daily;
	}

	/// <summary>切换形态：移除现有形态 buff，挂上目标形态 buff，执行进入效果。</summary>
	public static async Task SetForm(PlayerChoiceContext ctx, Creature creature, Form form, CardModel? source = null)
	{
		if (creature?.Player == null)
			return;

		if (GetForm(creature) == form)
			return;

		// 引导：真正进入形态时给力量/敏捷（已在目标形态时不触发，因为上面已 return）
		if (creature.GetPower<YachiyoGuidePower>() is { } guide)
			await guide.OnFormEntered(ctx, form);

		// 守候：每次真正「进入」形态时，本场战斗内所有守候的格挡 +2。
		// 用 PlayerCombatState.AllCards（官方 Claw 同款）：能覆盖手牌/抽牌堆/弃牌堆/消耗堆
		// 以及正在打出的 Play 区，避免漏掉打出中的那一张。
		if (creature.Player?.PlayerCombatState is { } pcs)
		{
			foreach (Cards.Uncommon.YachiyoWatch w in pcs.AllCards.OfType<Cards.Uncommon.YachiyoWatch>())
				w.Grow();
		}

		// 跨形态的每回合标记需要一个常驻载体
		if (YachiyoFormCyclePower.Get(creature) == null)
			await PowerCmd.Apply<YachiyoFormCyclePower>(ctx, creature, 1m, creature, null);

		// 三个形态 buff 互斥：先全部移除
		foreach (PowerModel? existing in new PowerModel?[]
		{
			creature.GetPower<YachiyoSongFormPower>(),
			creature.GetPower<YachiyoBattleFormPower>(),
			creature.GetPower<YachiyoFormPower>()
		})
		{
			if (existing != null)
				await PowerCmd.Remove(existing);
		}

		switch (form)
		{
			case Form.Song:
				await PowerCmd.Apply<YachiyoSongFormPower>(ctx, creature, 1m, creature, null);
				await YachiyoSongFormPower.OnEnter(ctx, creature);
				break;

			case Form.Battle:
				await PowerCmd.Apply<YachiyoBattleFormPower>(ctx, creature, 1m, creature, null);
				await YachiyoBattleFormPower.OnEnter(ctx, creature);

				// 记录「是这张牌触发了进入作战形态」：转出来的协作不该被它自己吃掉
				if (source != null)
					creature.GetPower<YachiyoCollaborationPower>()?.MarkJustConverted(source);
				break;

			default:
				await PowerCmd.Apply<YachiyoFormPower>(ctx, creature, 1m, creature, null);
				break;
		}

	}


	/// <summary>读取「上一张打出的牌是攻击牌」。</summary>
	public static bool LastWasAttack(Creature creature)
		=> YachiyoFormCyclePower.Get(creature)?.LastPlayedWasAttack ?? false;

	/// <summary>
	/// 从抽牌堆随机抽一张攻击牌到手上。
	/// 抽牌堆里没有攻击牌时先把弃牌堆洗入抽牌堆再重试。
	/// </summary>
	public static async Task DrawAttackCard(PlayerChoiceContext ctx, Creature creature)
	{
		Player? player = creature.Player;
		PlayerCombatState? pcs = player?.PlayerCombatState;
		if (player == null || pcs == null)
			return;

		List<CardModel> attacks = FindAttackCards(pcs);

		if (attacks.Count == 0)
		{
			await CardPileCmd.Shuffle(ctx, player);
			attacks = FindAttackCards(pcs);
		}

		if (attacks.Count == 0)
			return;

		// 联机必须用确定性 RNG：Random.Shared 两端序列不同 → 抽到不同牌 → StateDivergence
		CardModel? pick = player.RunState.Rng.CombatCardSelection.NextItem(attacks);
		if (pick == null)
			return;

		// 手牌已满时照常抽取，只是不进手牌、直接进弃牌堆
		PileType destination = pcs.Hand.Cards.Count >= CardPile.MaxCardsInHand
			? PileType.Discard
			: PileType.Hand;

		await CardPileCmd.Add(pick, destination, CardPilePosition.Top, null, false);
	}

	private static List<CardModel> FindAttackCards(PlayerCombatState pcs)
		=> pcs.DrawPile.Cards.Where(c => c != null && c.Type == CardType.Attack).ToList();
}
