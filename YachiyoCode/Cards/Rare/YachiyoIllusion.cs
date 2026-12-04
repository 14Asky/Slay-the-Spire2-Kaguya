using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 幻梦（稀有 · 2 费 · 能力）：当你打出记忆牌时，使其生成的残响耗能减少1能量。
/// 升级：费用 -1。
public sealed class YachiyoIllusion() : YachiyoCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoIllusionPower>(),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoIllusionPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
	}

	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
	/// <summary>悬停提示：记忆。</summary>
}
