using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 律动（罕见 · 1 费 · 能力）：你每获得1层旋律，就对所有敌人造成{PreludeDamage:diff()}点伤害。
/// 升级：伤害 1 → 2。
public sealed class YachiyoPrelude() : YachiyoCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoPreludePower>(),
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("PreludeDamage", 1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoPreludePower>(choiceContext, Owner.Creature,
			DynamicVars["PreludeDamage"].BaseValue, Owner.Creature, this);
	}

	protected override void OnUpgrade() => DynamicVars["PreludeDamage"].UpgradeValueBy(1m);   // 1 → 2
}
