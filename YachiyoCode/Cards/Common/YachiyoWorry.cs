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
using MegaCrit.Sts2.Core.Models.Powers;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 担忧（普通 · 0 费 · 技能）：给予{WeakPower:diff()}层虚弱。抽1张牌；若抽到技能牌，获得1层旋律。
/// 升级：虚弱 +1。
public sealed class YachiyoWorry() : YachiyoCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<WeakPower>(),
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WeakPower>(2m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (cardPlay.Target is { IsAlive: true } target)
			await PowerCmd.Apply<WeakPower>(choiceContext, target,
				DynamicVars[nameof(WeakPower)].BaseValue, Owner.Creature, this);

		IEnumerable<CardModel> drawn = await CardPileCmd.Draw(choiceContext, 1, Owner);

		if (drawn.Any(c => c != null && c.Type == CardType.Skill))
			await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
	}

	/// <summary>升级：费用 -1。</summary>
	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
