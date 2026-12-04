using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 习惯寂寞（稀有 · 0 费 · 技能）：退出当前形态。获得{Energy:energyIcons()}，抽{Cards:diff()}张牌。
/// 升级：能量 +1。
public sealed class YachiyoLoneliness() : YachiyoCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo),
			HoverTipFactory.FromPower<YachiyoFormPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new EnergyVar(1),
		new CardsVar(2)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Daily, this);
		await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
		await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
	}

	protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1m);
}
