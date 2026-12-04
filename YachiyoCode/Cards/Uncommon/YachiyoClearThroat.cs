using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 合奏（罕见 · 0 费 · 技能）：退出当前形态，获得2能量与{YachiyoMelodyPower:diff()}层旋律。
/// 升级：旋律 +1。
public sealed class YachiyoClearThroat() : YachiyoCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoFormPower>(),
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Daily;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<YachiyoMelodyPower>(1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Daily, this);
		await PlayerCmd.GainEnergy(2m, Owner);
		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);
	}


	protected override void OnUpgrade() => DynamicVars[nameof(YachiyoMelodyPower)].UpgradeValueBy(1m);
}
