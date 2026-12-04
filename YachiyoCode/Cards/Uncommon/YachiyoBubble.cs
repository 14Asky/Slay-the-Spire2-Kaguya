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

/// 泡影（罕见 · 1 费 · 能力）：每当你打出1张残响，抽{DrawPerEcho:diff()}张牌。
/// 升级：去除[gold]虚无[/gold]（抽牌数不变）。
public sealed class YachiyoBubble() : YachiyoCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
	/// <summary>虚无：回合结束时若仍在手牌，消耗。</summary>
	/// <summary>基础带【虚无】；升级后由 OnUpgrade 去除。</summary>
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];


	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBubblePower>(),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	private const string DrawKey = "DrawPerEcho";

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(DrawKey, 1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoBubblePower>(choiceContext, Owner.Creature,
			DynamicVars[DrawKey].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：去除虚无（抽牌数固定 1 张，不随升级变化）。</summary>

	/// <summary>升级：去除【虚无】。</summary>
	protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Ethereal);
}
