using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// wink☆~（罕见 · 1 费 · 攻击）：造成{CalculatedDamage:diff()}点伤害。歌姬形态下，每有1层旋律，
/// 这张牌就额外造成{ExtraDamage:diff()}点伤害。
/// 升级：基础伤害 +2；每层加成 +1。
public sealed class YachiyoFinale() : YachiyoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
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

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new CalculationBaseVar(6m),
		new ExtraDamageVar(3m),
		new CalculatedDamageVar(ValueProp.Move)
			.WithMultiplier((CardModel card, Creature? _) =>
				YachiyoFormPower.GetForm(card.Owner?.Creature) == YachiyoFormPower.Form.Song
					? YachiyoMelodyPower.GetTotal(card.Owner?.Creature)
					: 0m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await DamageCmd.Attack(DynamicVars.CalculatedDamage)
			.FromCard(this, cardPlay)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);
	}

	/// <summary>歌姬形态下才有「每层旋律额外 3 伤害」的加成。</summary>
	private bool CanBoostInSong
		=> Owner?.Creature != null && CurrentForm == YachiyoFormPower.Form.Song;

	/// <summary>金光 = 加成是否真的生效（对齐官方 PactsEnd 的写法）。</summary>
	protected override bool ShouldGlowGoldInternal => CanBoostInSong;

	protected override void OnUpgrade()
	{
		// 升级：基础 8 → 10，每层额外 4 → 5
		DynamicVars.CalculationBase.UpgradeValueBy(2m);
		DynamicVars.ExtraDamage.UpgradeValueBy(1m);
	}
	/// <summary>悬停提示：形态与旋律。</summary>
}
