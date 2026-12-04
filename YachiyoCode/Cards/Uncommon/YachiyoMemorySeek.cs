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

/// 沉思（罕见 · 1 费 · 能力）：回合结束时，若你拥有旋律，获得{BlockGain:diff()}点格挡。
/// 升级：格挡 5 → 7。
public sealed class YachiyoMemorySeek() : YachiyoCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
	private const string BlockKey = "BlockGain";

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromPower<YachiyoContemplatePower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(BlockKey, 5m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoContemplatePower>(choiceContext, Owner.Creature,
			DynamicVars[BlockKey].BaseValue, Owner.Creature, this);
	}

	protected override void OnUpgrade() => DynamicVars[BlockKey].UpgradeValueBy(1m);   // 5 → 6
}
