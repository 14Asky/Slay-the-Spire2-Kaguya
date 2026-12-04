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

/// 了解~（普通 · 1 费 · 技能）：获得{YachiyoCollaborationPower:diff()}层协作和{YachiyoMelodyPower:diff()}层旋律。消耗。
/// 升级：旋律 1 → 2，去除【消耗】。
public sealed class YachiyoBattlePrep() : YachiyoCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new PowerVar<YachiyoCollaborationPower>(4m),
		new PowerVar<YachiyoMelodyPower>(1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoCollaborationPower)].BaseValue, Owner.Creature, this);

		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：旋律 1 → 2，并去除【消耗】（协作保持 4）。</summary>
	protected override void OnUpgrade()
	{
		DynamicVars[nameof(YachiyoMelodyPower)].UpgradeValueBy(1m);
		RemoveKeyword(CardKeyword.Exhaust);
	}
}
