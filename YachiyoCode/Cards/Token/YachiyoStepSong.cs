using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Token;

/// 启奏（衍生 · 1 费 · 技能）：获得{Block:diff()}点格挡，获得{YachiyoMelodyPower:diff()}层{旋律}。
/// 退出当前形态，进入歌姬形态。消耗。
/// 升级：格挡 8→10、旋律 2→3。
[Pool(typeof(TokenCardPool))]
public sealed class YachiyoStepSong() : YachiyoCard(1, CardType.Skill, CardRarity.Token, TargetType.Self)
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

	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(8, ValueProp.Move),
		new PowerVar<YachiyoMelodyPower>(2m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardBlock(this, cardPlay);

		// 与「休止」同一套语义：先退出到日常形态，再进入歌姬形态，
		// 这样即使已经在歌姬形态也会重新触发进入奖励（音符舞）。
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Daily, this);
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Song, this);

		// 在歌姬形态下获得旋律，会吃到形态的 +1
		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：格挡 8 → 10，旋律 2 → 3。</summary>
	protected override void OnUpgrade()
	{
		DynamicVars.Block.UpgradeValueBy(2m);
		DynamicVars[nameof(YachiyoMelodyPower)].UpgradeValueBy(1m);
	}
}
