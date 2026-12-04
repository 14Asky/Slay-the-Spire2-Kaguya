using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 相遇（普通 · 0 费 · 技能）：进入歌姬形态，获得{YachiyoMelodyPower:diff()}层旋律。
/// 升级：旋律 +1。
public sealed class YachiyoEnsemble() : YachiyoCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoSongFormPower>(),
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Song;

	public override List<CardKeyword> CanonicalKeywords => [];

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<YachiyoMelodyPower>(1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 先进入歌姬形态（若已在则不变），再无条件获得 1 层旋律。
		// 顺序很重要：必须在形态切换之后给，才能吃到「歌姬形态下每次获得旋律额外 +1」。
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Song, this);

		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);
	}


	protected override void OnUpgrade() => DynamicVars[nameof(YachiyoMelodyPower)].UpgradeValueBy(1m);
}
