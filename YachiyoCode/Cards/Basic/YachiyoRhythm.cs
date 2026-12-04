using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Basic;

/// 前奏（基本 · 1 费 · 技能）：获得{YachiyoMelodyPower:diff()}层旋律。
/// 升级：旋律 2 → 3。
public sealed class YachiyoRhythm() : YachiyoCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<YachiyoMelodyPower>(2m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：旋律 2 → 3。</summary>
	protected override void OnUpgrade() => DynamicVars[nameof(YachiyoMelodyPower)].UpgradeValueBy(1m);
}
