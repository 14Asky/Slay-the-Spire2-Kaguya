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

namespace Yachiyo.Cards.Rare;

/// 故事开端（稀有 · 1 费 · 技能）：抽{Cards:diff()}张牌，获得等量的旋律。
/// 升级：费用 -1。
public sealed class YachiyoStoryStart() : YachiyoCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Innate, CardKeyword.Exhaust];

	protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		PlayerCombatState? pcs = Owner.PlayerCombatState;
		if (pcs == null)
			return;

		int before = pcs.Hand.Cards.Count;
		await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);

		int drawn = pcs.Hand.Cards.Count - before;
		if (drawn > 0)
			await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature, drawn, Owner.Creature, this);
	}

	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
