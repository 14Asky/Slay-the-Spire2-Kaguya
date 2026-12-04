using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 宠溺（稀有 · 1 费 · 能力）：获得{YachiyoMelodyPower:diff()}层旋律，获得{Energy:energyIcons()}，
/// 并将你的所有诅咒牌变化为[gold]余韵[/gold]。
/// 升级：变化出的余韵为升级版（旋律与能量数值不变）。
public sealed class YachiyoBurnout() : YachiyoCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new PowerVar<YachiyoMelodyPower>(3m),
		new EnergyVar(3)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);

		await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);

		// 把所有诅咒牌变化为余韵（升级版则变化为升级后的余韵）
		List<CardModel> curses = [];
		foreach (PileType pt in new[] { PileType.Hand, PileType.Draw, PileType.Discard, PileType.Exhaust })
			curses.AddRange(pt.GetPile(Owner).Cards.Where(x => x.Type == CardType.Curse));

		foreach (CardModel curse in curses.Distinct().ToList())
		{
			if (curse == null || CombatState == null)
				continue;

			if (CombatState.CreateCard<Token.YachiyoLingeringNote>(Owner) is not { } note)
				continue;

			if (IsUpgraded)
				CardCmd.Upgrade(note);

			await CardCmd.Transform(curse, note);
		}
	}

	/// <summary>升级：变化出的余韵为升级版（旋律与能量数值不变）。</summary>
	protected override void OnUpgrade()
	{
	}
}
