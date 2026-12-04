using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Cards;

namespace Yachiyo.Powers;

/// 记忆账本：记录本场战斗中打出过的记忆牌原型（按 Id 去重，复制体不单独记）。
/// 只给「记忆涌动」读取，对玩家不可见。
public sealed class YachiyoMemoryLedgerPower : YachiyoPower
{
	private readonly List<ModelId> _played = [];

	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Single;

	protected override bool IsVisibleInternal => false;

	public IReadOnlyList<ModelId> Played => _played;

	/// <summary>记录一张打出的记忆牌（没有账本时自动创建）。</summary>
	public static async Task Record(PlayerChoiceContext ctx, Creature creature, CardModel card)
	{
		if (creature == null || card == null)
			return;

		if (!YachiyoCard.IsMemoryCard(card))
			return;

		YachiyoMemoryLedgerPower? ledger = creature.GetPower<YachiyoMemoryLedgerPower>();

		if (ledger == null)
		{
			await PowerCmd.Apply<YachiyoMemoryLedgerPower>(ctx, creature, 1m, creature, null);
			ledger = creature.GetPower<YachiyoMemoryLedgerPower>();
		}

		ledger?.Add(card);
	}

	private void Add(CardModel card)
	{
		ModelId id = card.Id;
		if (_played.Contains(id))
			return;

		_played.Add(id);
	}
}
