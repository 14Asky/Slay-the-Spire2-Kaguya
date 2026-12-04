using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

using MegaCrit.Sts2.Core.Models.CardPools;
namespace Yachiyo.Cards.Status;

[Pool(typeof(TokenCardPool))]
/// 强制休眠（状态牌 · 无色 token）：回合结束时，若拥有至少1层旋律，消耗1层旋律并消耗本牌。
/// 升级：—。
public sealed class YachiyoForcedSleep() : YachiyoCard(-1, CardType.Status, CardRarity.Status, TargetType.None)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Unplayable];

	/// <summary>状态牌不可主动打出。</summary>
	protected override bool IsPlayable => false;

	public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Combat.CombatSide side,
		IEnumerable<Creature> participants)
	{
		await base.AfterSideTurnEnd(choiceContext, side, participants);

		Creature? self = Owner?.Creature;
		if (self?.Player == null || side != self.Side)
			return;

		if (Pile?.Type != PileType.Hand)
			return;

		if (YachiyoMelodyPower.GetTotal(self) < 1m)
			return;

		await YachiyoMelodyPower.Lose(choiceContext, self, 1m);
		await CardCmd.Exhaust(choiceContext, this);
	}
}
