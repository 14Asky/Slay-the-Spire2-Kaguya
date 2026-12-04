using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 加油（普通 · 1 费 · 攻击）：造成{Damage:diff()}点伤害，抽取{Cards:diff()}张攻击牌。打出后此牌洗入抽牌堆。
/// 升级：伤害 +3。
public sealed class YachiyoReturn() : YachiyoCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(8, ValueProp.Move),
		new CardsVar(1)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

		// 抽 1 张攻击牌（没有则什么都不抽）
		for (int i = 0; i < DynamicVars.Cards.IntValue; i++)
		{
			await YachiyoFormPower.DrawAttackCard(choiceContext, Owner.Creature);
		}
	}

	/// <summary>落入弃牌堆后改投抽牌堆随机位置（洗回）。</summary>
	public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
	{
		await base.AfterCardChangedPiles(card, oldPileType, clonedBy);

		if (card != this || oldPileType != PileType.Play || Pile?.Type != PileType.Discard)
			return;

		await CardPileCmd.Add(this, PileType.Draw, CardPilePosition.Random, null, false);
	}

	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
