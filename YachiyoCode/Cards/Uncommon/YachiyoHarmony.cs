using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 和声（罕见 · 1 费 · 能力）：每当你打出3张牌，获得{YachiyoHarmonyPower:diff()}层旋律。
/// 升级：获得的旋律 1 → 2 层。
public sealed class YachiyoHarmony() : YachiyoCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoHarmonyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<YachiyoHarmonyPower>(1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoHarmonyPower>(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoHarmonyPower)].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：添加固有。</summary>
	/// <summary>升级：每次获得的旋律 1 → 2 层。</summary>
	protected override void OnUpgrade() => DynamicVars[nameof(YachiyoHarmonyPower)].UpgradeValueBy(1m);
}
