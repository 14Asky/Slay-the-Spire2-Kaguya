using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Yachiyo.Powers;

/// 形态循环记录（隐藏、常驻）：因为形态 buff 会随切换被移除，
/// 「每回合第一次进入」和「上一张打出的牌」这类跨形态的标记必须存在不随形态消失的地方。
public sealed class YachiyoFormCyclePower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Single;

	protected override bool IsVisibleInternal => false;

	/// <summary>本回合是否已经进入过歌姬形态。</summary>
	public bool SongEnteredThisTurn { get; set; }

	/// <summary>本回合是否已经进入过作战形态。</summary>
	public bool BattleEnteredThisTurn { get; set; }

	/// <summary>上一张打出的牌是否为攻击牌。</summary>
	public bool LastPlayedWasAttack { get; private set; }

	/// <summary>取得（必要时创建）循环记录。</summary>
	public static YachiyoFormCyclePower? Get(Creature? creature)
		=> creature?.GetPower<YachiyoFormCyclePower>();

	/// <summary>记录上一张打出的牌类型，并登记记忆账本。</summary>
	public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayed(choiceContext, cardPlay);

		Creature? self = Owner;
		if (self?.Player == null || cardPlay.Player != self.Player)
			return;

		LastPlayedWasAttack = cardPlay.Card.Type == CardType.Attack;

		await YachiyoMemoryLedgerPower.Record(choiceContext, self, cardPlay.Card);
	}

	/// <summary>回合开始时重置「本回合第一次」的标记。</summary>
	public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants,
		ICombatState combatState)
	{
		await base.AfterSideTurnStart(side, participants, combatState);

		Creature? self = Owner;
		if (self?.Player == null || side != self.Side)
			return;

		SongEnteredThisTurn = false;
		BattleEnteredThisTurn = false;
		LastPlayedWasAttack = false;
	}
}
