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

/// 直播配信（普通 · 0 费 · 技能）：获得{Block:diff()}点格挡。若拥有旋律，进入歌姬形态。
/// 升级：格挡 +2。
public sealed class YachiyoSing() : YachiyoCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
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

	protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(4, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardBlock(this, cardPlay);

		if (CanEnterSong)
			await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Song, this);
	}

	/// <summary>拥有旋律时才能进入歌姬形态。</summary>
	private bool CanEnterSong
		=> Owner?.Creature != null && YachiyoMelodyPower.GetTotal(Owner.Creature) >= 1m;

	/// <summary>金光 = 进形态是否真的生效（对齐官方 PactsEnd 的写法）。</summary>
	protected override bool ShouldGlowGoldInternal => CanEnterSong;


	protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2m);
}
