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

/// 保证（普通 · 1 费 · 技能）：获得{Block:diff()}点格挡。获得{YachiyoMelodyPower:diff()}层旋律。
/// 升级：格挡 +2；旋律 +1。
public sealed class YachiyoConsolidate() : YachiyoCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(8, ValueProp.Move),
		new PowerVar<YachiyoMelodyPower>(1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardBlock(this, cardPlay);
		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);
	}

	protected override void OnUpgrade()
	{
		DynamicVars.Block.UpgradeValueBy(2m);
		DynamicVars[nameof(YachiyoMelodyPower)].UpgradeValueBy(1m);
	}
}
