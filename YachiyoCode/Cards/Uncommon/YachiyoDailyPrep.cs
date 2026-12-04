using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 辛苦了（罕见 · 1 费 · 能力）：每回合开始时和结束时，若你处于日常形态，获得 1 层积蓄。
/// 升级：添加【固有】。
public sealed class YachiyoDailyPrep() : YachiyoCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoFormPower>(),
			HoverTipFactory.FromPower<YachiyoDailyPrepPower>(),
			HoverTipFactory.FromPower<YachiyoSavingsPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Daily;

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoDailyPrepPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
	}

	/// <summary>升级：添加【固有】。</summary>
	protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
