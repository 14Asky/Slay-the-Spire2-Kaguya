using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Yachiyo.Powers;

/// 起舞：本回合内，每打出一张技能牌获得 1 层旋律，每打出一张攻击牌获得 1 层协作。
/// 只在本回合生效；打出「起舞」自身的那一次不计数（_skipNext）。
public sealed class YachiyoDancePower : YachiyoPower
{
	private bool _skipNext = true;

	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Single;

	public override PowerInstanceType InstanceType => PowerInstanceType.None;

	public override bool AllowNegative => false;

	public override int DisplayAmount => 0;

	public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayed(choiceContext, cardPlay);

		Creature? self = Owner;
		if (self?.Player == null || cardPlay.Player != self.Player)
			return;

		// 第一张是「起舞」自己，跳过
		if (_skipNext)
		{
			_skipNext = false;
			return;
		}

		if (cardPlay.Card.Type == CardType.Skill)
			await YachiyoMelodyPower.Gain(choiceContext, self, 1m, self, null);
		else if (cardPlay.Card.Type == CardType.Attack)
			await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, self, 1m, self, null);
	}

	/// <summary>回合结束自动消失。</summary>
	public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
		IEnumerable<Creature> participants)
	{
		await base.AfterSideTurnEnd(choiceContext, side, participants);

		Creature? self = Owner;
		if (self?.Player == null || side != self.Side)
			return;

		await PowerCmd.Remove(this);
	}
}
