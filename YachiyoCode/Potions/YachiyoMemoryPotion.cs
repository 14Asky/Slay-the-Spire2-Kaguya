using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Character;

namespace Yachiyo.Potions;

/// <summary>
/// 回忆药水（罕见）：为一个友方角色加入 2 张[gold]升级后[/gold]的[gold]记忆[/gold]牌。
/// 只从该角色的卡池里挑带「记忆」词条的牌。
/// </summary>
public sealed class YachiyoMemoryPotion : YachiyoPotions
{
	public const int CardCount = 2;

	public override PotionRarity Rarity => PotionRarity.Uncommon;

	public override PotionUsage Usage => PotionUsage.CombatOnly;

	public override TargetType TargetType => TargetType.AnyPlayer;

	protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
	{
		PotionModel.AssertValidForTargetedPotion(target);
		Player player = target!.Player;

		// 固定从「八千代」卡池取记忆牌 —— 不随目标角色变化，
		// 否则指定官方角色时其卡池里没有「记忆」词条，药水会静默失效。
		List<CardModel> pool = ModelDb.CardPool<YachiyoCardPool>()
			.GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint)
			.Where(c => c.Keywords.Contains(YachiyoKeywords.Memory))
			.ToList();

		if (pool.Count == 0)
			return;

		List<CardModel> picks = CardFactory
			.GetDistinctForCombat(player, pool, CardCount, player.RunState.Rng.CombatCardGeneration)
			.ToList();

		foreach (CardModel card in picks)
		{
			if (!card.IsUpgraded)
				CardCmd.Upgrade(card);

			card.SetToFreeThisTurn();
			await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, player);
		}
	}
}
