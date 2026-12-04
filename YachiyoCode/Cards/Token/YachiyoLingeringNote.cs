using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Token;

[Pool(typeof(TokenCardPool))]
/// 余韵（衍生 · 0 费 · 技能）：抽{Cards:diff()}张牌。下个回合开始时获得{Energy:diff()}点能量。
/// 升级：抽牌 1 → 2（能量不变）。
public sealed class YachiyoLingeringNote() : YachiyoCard(0, CardType.Skill, CardRarity.Token, TargetType.Self)
{
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return [HoverTipFactory.FromPower<EnergyNextTurnPower>()];
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new CardsVar(1),
		new EnergyVar(1)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);

		await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature,
			DynamicVars.Energy.BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：抽牌 1 → 2（下回合能量不变）。</summary>
	protected override void OnUpgrade()
	{
		DynamicVars.Cards.UpgradeValueBy(1m);
	}

}
