using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Yachiyo.Powers;

/// 泡影：每当你打出一张「残响」，抽 1 张牌。
public sealed class YachiyoBubblePower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override PowerInstanceType InstanceType => PowerInstanceType.None;

	public override bool AllowNegative => false;

	public override int DisplayAmount => (int)Amount;

	public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayed(choiceContext, cardPlay);

		Creature? self = Owner;
		if (self?.Player == null || cardPlay.Player != self.Player)
			return;

		// 只认「记忆」或「残响」这两类牌，其它牌打出不触发
		bool isMemory = cardPlay.Card.Keywords.Contains(YachiyoKeywords.Memory);
		bool isEcho = cardPlay.Card.Keywords.Contains(YachiyoKeywords.Echo);
		if (!isMemory && !isEcho)
			return;

		// 必须用调用方传进来的 choiceContext（与官方 ViciousPower 一致）。
		// 之前用 new BlockingPlayerChoiceContext() 会另起一个本地阻塞上下文，
		// 联机时抽牌不挂在当前 NetworkAction 上，导致两端抽牌结果不同步。
		await CardPileCmd.Draw(choiceContext, Amount, self.Player);
	}
}
