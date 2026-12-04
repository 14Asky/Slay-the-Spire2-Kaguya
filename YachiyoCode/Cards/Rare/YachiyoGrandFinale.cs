using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Cards.Token;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 雀跃（稀有 · 1 费 · 能力）：每回合开始时，选择1张手牌变化为[gold]余韵[/gold]。
/// 升级：追加[gold]固有[/gold]。
public sealed class YachiyoGrandFinale() : YachiyoCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromCard<YachiyoLingeringNote>(),
			HoverTipFactory.FromPower<YachiyoGrandFinalePower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<YachiyoGrandFinalePower>(1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoGrandFinalePower>(
			choiceContext, Owner.Creature, DynamicVars[nameof(YachiyoGrandFinalePower)].BaseValue,
			Owner.Creature, this);
	}

	/// <summary>升级：追加固有（战斗开始时必定在起始手牌）。</summary>

	/// <summary>升级：添加【固有】。</summary>
	protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
