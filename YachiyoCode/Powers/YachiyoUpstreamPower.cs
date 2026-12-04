using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Powers;

/// 新生：每当你打出一张记忆牌，生成 1 张它的「残响」复制（去除记忆、附加残响）加入弃牌堆。
/// 残响自带虚无 + 消耗，不会堆积。
public sealed class YachiyoUpstreamPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayed(choiceContext, cardPlay);

		if (Owner?.Player == null || cardPlay.Player != Owner.Player || Amount <= 0m)
			return;

		CardModel? played = cardPlay.Card;
		if (played == null || !played.Keywords.Contains(YachiyoKeywords.Memory))
			return;

		for (int i = 0; i < (int)Amount; i++)
		{
			CardModel copy = played.CreateClone();
			// 残响复制：去掉【记忆】，换上【残响】
			copy.RemoveKeyword(YachiyoKeywords.Memory);
			copy.AddKeyword(YachiyoKeywords.Echo);

			CardPileAddResult upResult = await CardPileCmd.AddGeneratedCardToCombat(
				copy, PileType.Discard, Owner.Player, CardPilePosition.Top);
			CardCmd.PreviewCardPileAdd(upResult);
		}
	}
}
