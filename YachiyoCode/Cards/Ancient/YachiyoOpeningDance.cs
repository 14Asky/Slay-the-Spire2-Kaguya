using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Yachiyo.Cards.Token;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Ancient;

/// 起舞（先古 · 0 费 · 技能）：从启奏与连携中选择 1 张加入手牌，然后将另外一张洗入抽牌堆。
/// 升级：选中的那张以升级版加入手牌。
public sealed class YachiyoOpeningDance() : YachiyoCard(0, CardType.Skill, CardRarity.Ancient, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromCard<YachiyoStepSong>(),
			HoverTipFactory.FromCard<YachiyoLinkStrike>()
		};
	}

	/// <summary>升级后加入手牌的是升级版 —— 描述用 {IfUpgraded:show:A|B} 呈现。</summary>
	protected override IEnumerable<DynamicVar> CanonicalVars =>
		[new IfUpgradedVar(UpgradeDisplay.Normal)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		List<CardModel> options = [];

		if (CombatState?.CreateCard<YachiyoStepSong>(Owner) is { } step)
			options.Add(step);

		if (CombatState?.CreateCard<YachiyoLinkStrike>(Owner) is { } link)
			options.Add(link);

		if (options.Count == 0)
			return;

		if (IsUpgraded)
		{
			foreach (CardModel option in options)
				CardCmd.Upgrade(option);
		}

		CardModel? picked = await CardSelectCmd.FromChooseACardScreen(
			choiceContext, options, Owner, canSkip: false);

		if (picked == null)
			return;

		// 选中的加入手牌
		await CardPileCmd.AddGeneratedCardToCombat(picked, PileType.Hand, Owner);

		// 另外一张洗入抽牌堆（升级后也一样）
		foreach (CardModel other in options.Where(c => !ReferenceEquals(c, picked)).ToList())
			await CardPileCmd.AddGeneratedCardToCombat(other, PileType.Draw, Owner, CardPilePosition.Random);
	}
	/// <summary>悬停提示：可选的两种 token。</summary>
}
