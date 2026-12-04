using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 玩乐（稀有 · 2 费 · 能力）：回合开始时，获得{Energy:energyIcons()}（最大能量上限 +N），并退出当前{形态}。
/// 升级：能量 1 → 2。
public sealed class YachiyoPlay() : YachiyoCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.ForEnergy(this),
			HoverTipFactory.FromPower<YachiyoFormPower>(),
			HoverTipFactory.FromPower<YachiyoSongFormPower>(),
			HoverTipFactory.FromPower<YachiyoBattleFormPower>(),
			HoverTipFactory.FromPower<YachiyoPlayPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoPlayPower>(choiceContext, Owner.Creature,
			DynamicVars.Energy.BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：获得能量 1 → 2。</summary>
	protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1m);
}
