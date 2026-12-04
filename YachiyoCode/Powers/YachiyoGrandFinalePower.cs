using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Powers;

/// 雀跃：每回合开始时，选择「层数」张手牌变化为「余韵」（升级版则变化为升级后的余韵）。
/// 参考官方 TyrannyPower（回合开始选牌）+ Begone（选牌变化）。
public sealed class YachiyoGrandFinalePower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);

		Creature? self = Owner;
		if (self == null || player != self.Player || self.CombatState == null || Amount <= 0m)
			return;

		int count = (int)Amount;

		// 手牌为空时直接跳过，避免弹出空选择框
		if (PileType.Hand.GetPile(self.Player).Cards.Count == 0)
			return;

		count = System.Math.Min(count, PileType.Hand.GetPile(self.Player).Cards.Count);

		List<CardModel> picked = (await CardSelectCmd.FromHand(
			choiceContext, self.Player,
			new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, count),
			null,
			this)).ToList();

		foreach (CardModel card in picked)
		{
			if (card == null)
				continue;

			if (self.CombatState.CreateCard<Cards.Token.YachiyoLingeringNote>(self.Player) is not { } note)
				continue;

			await CardCmd.Transform(card, note);
		}
	}
}
