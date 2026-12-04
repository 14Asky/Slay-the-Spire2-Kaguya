using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 迎接（普通 · 1 费 · 技能）：抽{Cards:diff()}张牌，退出当前形态。
/// 升级：抽牌 +1。
public sealed class YachiyoWelcome() : YachiyoCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoFormPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Daily;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Daily, this);
	}


	protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}
