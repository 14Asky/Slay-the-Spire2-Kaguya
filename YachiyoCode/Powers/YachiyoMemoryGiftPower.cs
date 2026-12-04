using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Powers;

/// 八百代神明：回合开始时获得「当前回合数」层旋律，并随机将「层数」张记忆牌加入手牌（本回合免费）。
/// 状态用私有字段记录（官方 LullabyPower/SlothPower 同款写法）：
/// 联机靠**确定性模拟**保证两端一致 —— 随机源必须是 RunState.Rng。
public sealed class YachiyoMemoryGiftPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
		[HoverTipFactory.FromKeyword(YachiyoKeywords.Memory)];

	private readonly HashSet<CardModel> _freeThisTurn = [];

	public bool IsFree(CardModel card) => _freeThisTurn.Contains(card);

	public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants,
		ICombatState combatState)
	{
		if (side != CombatSide.Player || Owner?.Player == null)
			return;

		_freeThisTurn.Clear();

		// 旋律 = 当前回合数（不随叠加层数变化）
		int turn = Owner.Player.PlayerCombatState?.TurnNumber ?? 1;
		if (turn > 0)
			await YachiyoMelodyPower.Gain(new BlockingPlayerChoiceContext(), Owner, turn, Owner, null);

		// 从角色卡池随机生成「记忆」牌（对齐辉夜 SeekMemories 的写法），
		// 而不是从现有牌堆里翻牌 —— 牌堆里不一定有记忆牌，那样会一张都给不出来。
		if (Owner.Player.Character.CardPool is not Yachiyo.Character.YachiyoCardPool charPool)
			return;

		List<CardModel> memoryPool = charPool
			.GetUnlockedCards(Owner.Player.UnlockState, Owner.Player.RunState.CardMultiplayerConstraint)
			.Where(c => c.Keywords.Contains(YachiyoKeywords.Memory))
			.ToList();

		if (memoryPool.Count == 0)
			return;

		// 各层独立：N 层各生成 1 张
		int count = (int)Amount;
		for (int i = 0; i < count; i++)
		{
			// 确定性随机（联机两端同种子）
			CardModel? pick = CardFactory.GetDistinctForCombat(
				Owner.Player,
				memoryPool,
				1,
				Owner.Player.RunState.Rng.CombatCardGeneration).FirstOrDefault();

			if (pick == null)
				break;

			_freeThisTurn.Add(pick);
			await CardPileCmd.AddGeneratedCardToCombat(pick, PileType.Hand, Owner.Player, CardPilePosition.Top);
			pick.SetToFreeThisTurn();
		}
	}
	/// <summary>本回合赠送的记忆牌免费打出。</summary>
	public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
	{
		modifiedCost = originalCost;
		if (!IsFree(card))
			return false;
		modifiedCost = 0m;
		return true;
	}
}
