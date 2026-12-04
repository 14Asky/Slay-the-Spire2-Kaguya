using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using System.Collections.Generic;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 月读领域（罕见 · 2 费 · 能力）：每回合开始时获得{FieldLayers:diff()}层旋律和{FieldLayers:diff()}层协作。
/// 升级：费用 2 → 1（层数不变）。
public sealed class YachiyoTsukuyomiField() : YachiyoCard(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromPower<YachiyoTsukuyomiFieldPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("FieldLayers", 1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoTsukuyomiFieldPower>(choiceContext, Owner.Creature,
			DynamicVars["FieldLayers"].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：费用 2 → 1（每回合层数不变）。</summary>
	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
