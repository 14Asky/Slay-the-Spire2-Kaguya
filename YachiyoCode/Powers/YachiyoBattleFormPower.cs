using MegaCrit.Sts2.Core.Entities.Cards;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Yachiyo.Powers;

namespace Yachiyo.Powers;

/// 作战形态（独立 buff）：进入时抽一张攻击牌；每回合第一次进入把所有旋律转成等量协作。
public sealed class YachiyoBattleFormPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Single;

	public override int DisplayAmount => 0;

	/// <summary>悬停提示：说明「作战形态下 1 旋律 = 1 协作」。</summary>
	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoMelodyPower>(),
	];

	/// <summary>
	/// 作战形态的基础机制：每当自己打出一张攻击牌，获得 1 层【协作】。
	/// （「获得旋律自动转协作」在 <see cref="YachiyoMelodyPower.Gain"/> 里按形态处理。）
	/// </summary>
	public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayed(choiceContext, cardPlay);

		Creature? self = Owner;
		if (self == null || cardPlay.Player != self.Player)
			return;

		if (cardPlay.Card.Type != CardType.Attack)
			return;

		await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, self, 1m, self, cardPlay.Card);
	}

	/// <summary>进入作战形态时的结算（由 YachiyoFormPower.SetForm 调用）。</summary>
	public static async Task OnEnter(PlayerChoiceContext ctx, Creature creature)
	{
		await YachiyoFormPower.DrawAttackCard(ctx, creature);

		YachiyoFormCyclePower? cycle = YachiyoFormCyclePower.Get(creature);
		if (cycle != null && !cycle.BattleEnteredThisTurn)
		{
			// 每回合第一次进入：把现有旋律全部转成协作
			cycle.BattleEnteredThisTurn = true;

			decimal total = YachiyoMelodyPower.GetTotal(creature);
			if (total > 0m)
			{
				await PowerCmd.Apply<YachiyoCollaborationPower>(ctx, creature, total, creature, null);
				await YachiyoMelodyPower.ConsumeAll(ctx, creature);
			}
		}

		// 积蓄每次都转化（不依赖「本回合第一次」）：作战形态下转为等层数【协作】。
		await YachiyoSavingsPower.ConvertToCollaboration(ctx, creature);
	}
}
