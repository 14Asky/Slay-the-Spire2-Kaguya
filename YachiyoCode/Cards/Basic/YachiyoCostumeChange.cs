using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Cards.Basic;
using Yachiyo.Cards.Token;

namespace Yachiyo.Cards.Basic;

/// 变装（基本 · 1 费 · 技能）：从久等了！与伞切中选择1张加入手牌。
/// 升级：生成的牌为升级版。
public sealed class YachiyoCostumeChange() : YachiyoCard(0, CardType.Skill, CardRarity.Basic, TargetType.Self), ITranscendenceCard
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromCard<YachiyoMakeup>(),
			HoverTipFactory.FromCard<YachiyoUmbrellaSlash>()
		};
	}

	/// <summary>升级后加入手牌的是升级版 —— 描述用 {IfUpgraded:show:A|B} 呈现。</summary>
	protected override IEnumerable<DynamicVar> CanonicalVars =>
		[new IfUpgradedVar(UpgradeDisplay.Normal)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		List<CardModel> options = [];

		if (CombatState?.CreateCard<YachiyoMakeup>(Owner) is { } makeup)
			options.Add(makeup);

		if (CombatState?.CreateCard<YachiyoUmbrellaSlash>(Owner) is { } slash)
			options.Add(slash);

		if (options.Count == 0)
			return;

		if (IsUpgraded)
		{
			foreach (CardModel option in options)
				CardCmd.Upgrade(option);
		}

		CardModel? picked = await CardSelectCmd.FromChooseACardScreen(
			choiceContext, options, Owner, canSkip: false);

		if (picked != null)
			await CardPileCmd.AddGeneratedCardToCombat(picked, PileType.Hand, Owner);
	}

	/// <summary>「古老牙齿」超脱：变装 → 起舞。</summary>
	public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<Ancient.YachiyoOpeningDance>();

	/// <summary>悬停提示：能生成的两种 token。</summary>
}
