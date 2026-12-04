using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

using MegaCrit.Sts2.Core.Models.CardPools;
namespace Yachiyo.Cards.Token;

[Pool(typeof(TokenCardPool))]
/// 久等了！（衍生 · 1 费 · 技能）：获得{Block:diff()}点格挡，获得{YachiyoMelodyPower:diff()}层旋律，进入歌姬形态。
/// 升级：格挡 6 → 8，旋律 1 → 2。
public sealed class YachiyoMakeup() : YachiyoCard(1, CardType.Skill, CardRarity.Token, TargetType.Self)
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
		new BlockVar(6, ValueProp.Move),
		new PowerVar<YachiyoMelodyPower>(1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardBlock(this, cardPlay);

		// 先进入歌姬形态，再获得旋律：这样能吃到形态的「获得旋律 +1」
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Song, this);

		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：格挡 6 → 8，旋律 1 → 2。</summary>
	protected override void OnUpgrade()
	{
		DynamicVars.Block.UpgradeValueBy(2m);
		DynamicVars[nameof(YachiyoMelodyPower)].UpgradeValueBy(1m);
	}
}
