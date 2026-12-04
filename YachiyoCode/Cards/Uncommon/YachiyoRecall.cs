using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 流光（罕见 · 1 费 · 技能）：获得{Block:diff()}点格挡，获得{YachiyoMelodyPower:diff()}层{旋律}。
/// {歌姬形态}下，则会获得格挡 2 次。升级：格挡 6 → 8。
public sealed class YachiyoRecall() : YachiyoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	protected override FormTip ShowFormTips => FormTip.Song;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(6, ValueProp.Move),
		new PowerVar<YachiyoMelodyPower>(2m)
	];

	/// <summary>当前处于歌姬形态 → 格挡结算两次。</summary>
	private bool InSongForm
		=> Owner?.Creature != null && CurrentForm == YachiyoFormPower.Form.Song;

	/// <summary>金光 = 歌姬形态，格挡翻倍会生效。</summary>
	protected override bool ShouldGlowGoldInternal => InSongForm;

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 格挡：歌姬形态下结算两次（不是这张牌打出两次）
		int blockTimes = InSongForm ? 2 : 1;
		for (int i = 0; i < blockTimes; i++)
			await CommonActions.CardBlock(this, cardPlay);

		// 旋律只给一次
		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：格挡 7 → 9。</summary>
	protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2m);
}
