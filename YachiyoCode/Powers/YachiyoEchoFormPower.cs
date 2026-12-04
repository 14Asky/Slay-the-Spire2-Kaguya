using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Powers;

/// 余音形态：**每回合第一次打出的第 3 张牌**，获得该牌的「残响」复制并免费打出。
/// <para>
/// 层数 = 复制数量：打出 2 张余音形态 → 第 3 张牌获得 2 张残响复制。
/// 每回合只触发一次（第 3 张那一瞬间），之后的第 6、9 张不再触发。
/// </para>
public sealed class YachiyoEchoFormPower : YachiyoPower
{
	/// <summary>本回合已打出的牌数。</summary>
	private int _playedThisTurn;

	/// <summary>本回合是否已经触发过。</summary>
	private bool _triggeredThisTurn;

	public override PowerType Type => PowerType.Buff;

	/// <summary>可叠层：层数 = 每次触发生成的复制数量。</summary>
	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayed(choiceContext, cardPlay);

		if (Owner?.Player == null || cardPlay.Player != Owner.Player || Amount <= 0m)
			return;

		// 只统计「真正打出的第一段」，自动打出的复制不重复计数
		if (cardPlay.PlayIndex != 0)
			return;

		if (_triggeredThisTurn)
			return;

		_playedThisTurn++;
		if (_playedThisTurn < 3)
			return;

		_triggeredThisTurn = true;

		CardModel? played = cardPlay.Card;
		if (played == null)
			return;

		// 各层独立：每 1 层余音形态生成 1 张残响复制
		int copies = (int)Amount;
		for (int i = 0; i < copies; i++)
		{
			CardModel copy = played.CreateClone();
			copy.RemoveKeyword(YachiyoKeywords.Memory);
			copy.AddKeyword(YachiyoKeywords.Echo);

			await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner.Player, CardPilePosition.Top);
			copy.SetToFreeThisTurn();
		}
	}

	public override async Task AfterSideTurnStart(MegaCrit.Sts2.Core.Combat.CombatSide side,
		System.Collections.Generic.IReadOnlyList<MegaCrit.Sts2.Core.Entities.Creatures.Creature> participants,
		MegaCrit.Sts2.Core.Combat.ICombatState combatState)
	{
		await base.AfterSideTurnStart(side, participants, combatState);

		if (Owner?.Player == null || side != Owner.Side)
			return;

		_playedThisTurn = 0;
		_triggeredThisTurn = false;
	}
}
