using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace Yachiyo.Potions;

/// <summary>
/// 安可药水（稀有）：为一友方角色选择其[gold]消耗堆[/gold]中的 1 张牌，
/// 获得该牌的复制（加入手牌），并使其获得[gold]华彩[/gold]。
/// </summary>
public sealed class YachiyoEncorePotion : YachiyoPotions
{
	public const decimal GlamAmount = 1m;

	public override PotionRarity Rarity => PotionRarity.Rare;

	public override PotionUsage Usage => PotionUsage.CombatOnly;

	public override TargetType TargetType => TargetType.AnyPlayer;

	protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
	{
		PotionModel.AssertValidForTargetedPotion(target);
		Player player = target!.Player;

		List<CardModel> exhaust = CardPile.GetCards(player, PileType.Exhaust).ToList();
		if (exhaust.Count == 0)
			return;

		CardModel? picked = await CardSelectCmd.FromChooseACardScreen(
			choiceContext, exhaust, player, canSkip: true);

		if (picked == null)
			return;

		CardModel copy = picked.CreateClone();

		// 华彩：每场战斗可重放一次（与官方「亮片」遗物同一套附魔）
		Glam glam = ModelDb.Enchantment<Glam>();
		if (glam.CanEnchant(copy))
			CardCmd.Enchant<Glam>(copy, GlamAmount);

		copy.SetToFreeThisTurn();

		await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, player);
	}
}
