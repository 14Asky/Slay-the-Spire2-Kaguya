using System.Collections.Generic;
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

/// 引导：每回合开始时，从「妆点」和「伞切」中选一张加入手牌。
/// 层数 = 每回合给的张数；<see cref="Upgraded"/> 为真时给的是升级版。
public sealed class YachiyoGuidePower : YachiyoPower
{
	/// <summary>给的是升级版（由卡牌打出时设置，不随层数变化）。</summary>
	public bool Upgraded { get; set; }

	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override PowerInstanceType InstanceType => PowerInstanceType.None;

	public override bool AllowNegative => false;

	public override int DisplayAmount => (int)Amount;

	/// <summary>真正进入形态时（由 YachiyoFormPower.SetForm 调用）：作战 → +1 力量，歌姬 → +1 敏捷。</summary>
	public async Task OnFormEntered(PlayerChoiceContext choiceContext, YachiyoFormPower.Form form)
	{
		Creature? self = Owner;
		if (self == null || Amount <= 0m)
			return;

		if (form == YachiyoFormPower.Form.Battle)
			await PowerCmd.Apply<MegaCrit.Sts2.Core.Models.Powers.StrengthPower>(choiceContext, self, 1m, self, null);
		else if (form == YachiyoFormPower.Form.Song)
			await PowerCmd.Apply<MegaCrit.Sts2.Core.Models.Powers.DexterityPower>(choiceContext, self, 1m, self, null);
	}

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);

		Creature? self = Owner;
		if (self == null || player != self.Player || self.CombatState == null || Amount <= 0m)
			return;

		List<CardModel> options = [];

		if (self.CombatState.CreateCard<Cards.Token.YachiyoMakeup>(player) is { } makeup)
		{
			if (Upgraded) CardCmd.Upgrade(makeup);
			options.Add(makeup);
		}

		if (self.CombatState.CreateCard<Cards.Token.YachiyoUmbrellaSlash>(player) is { } slash)
		{
			if (Upgraded) CardCmd.Upgrade(slash);
			options.Add(slash);
		}

		if (options.Count == 0)
			return;

		CardModel? picked = await CardSelectCmd.FromChooseACardScreen(
			choiceContext, options, player, canSkip: true);

		if (picked == null)
			return;

		// 先放一张（已经弹出的那张），剩下的按层数补齐
		for (int i = 0; i < (int)Amount; i++)
		{
			CardModel card = i == 0 ? picked : (CardModel)picked.CreateClone();
			await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, player);
		}
	}
}
