using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Yachiyo.Cards.Token;

namespace Yachiyo.Powers;

/// 鼓劲：每回合开始时，若自己不处于作战形态，则将一张「伞切」加入手牌。
public sealed class YachiyoCheerPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	/// <summary>可叠加：层数 = 每回合生成的伞切张数。</summary>
	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromCard<YachiyoUmbrellaSlash>(),
	];

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);

		Creature? self = Owner;
		if (self == null || player != self.Player || self.CombatState == null)
			return;

		// 作战形态下不给牌
		if (YachiyoFormPower.GetForm(self) == YachiyoFormPower.Form.Battle)
			return;

		// 层数 = 生成张数；生成的伞切费用只在打出前 -1
		List<Cards.Token.YachiyoUmbrellaSlash> slashes = [];
		for (int i = 0; i < (int)Amount; i++)
		{
			if (self.CombatState.CreateCard<Cards.Token.YachiyoUmbrellaSlash>(player) is { } slash)
			{
				slash.EnergyCost.AddUntilPlayed(-1, reduceOnly: true);
				slashes.Add(slash);
			}
		}

		if (slashes.Count == 0)
			return;

		await CardPileCmd.AddGeneratedCardsToCombat(slashes, PileType.Hand, player);
	}
}
