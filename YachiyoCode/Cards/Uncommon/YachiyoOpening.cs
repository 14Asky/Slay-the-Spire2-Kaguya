using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 自我介绍（罕见 · 3 费 · 技能）：获得{Block:diff()}点格挡。
/// 当你在{日常形态}打出时，获得{YachiyoSavingsPower:diff()}层{积蓄}，本场战斗中这张牌耗能减少 1。
/// 保留。升级：添加【固有】。
public sealed class YachiyoOpening() : YachiyoCard(3, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	/// <summary>基础带【保留】。</summary>
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

	protected override FormTip ShowFormTips => FormTip.Daily;

	/// <summary>悬停提示：形态 + 积蓄（与官方卡一致，直接列出需要说明的 buff）。</summary>
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoFormPower>(),
			HoverTipFactory.FromPower<YachiyoSavingsPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(18, ValueProp.Move),
		new PowerVar<YachiyoSavingsPower>(2m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardBlock(this, cardPlay);

		if (CurrentForm != YachiyoFormPower.Form.Daily)
			return;

		// 日常形态：获得 2 层积蓄 + 本场战斗这张牌耗能 -1
		await YachiyoSavingsPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoSavingsPower)].BaseValue);

		if (Owner?.Creature != null)
			EnergyCost.AddThisCombat(-1);
	}

	/// <summary>金光 = 日常形态，积蓄与减费会生效。</summary>
	protected override bool ShouldGlowGoldInternal => Owner?.Creature != null
		&& CurrentForm == YachiyoFormPower.Form.Daily;

	/// <summary>升级：添加【固有】。</summary>
	protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
