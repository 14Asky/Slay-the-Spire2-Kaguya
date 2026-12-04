using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Cards.Basic;
using Yachiyo.Cards.Token;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 引导（稀有 · 2 费 · 能力）：回合开始时从伞切和久等了！中选1张加入手牌；
/// 进入作战形态获得1点力量，进入歌姬形态获得1点敏捷。
/// 升级：添加保留。
public sealed class YachiyoGuidance() : YachiyoCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromCard<YachiyoMakeup>(),
			HoverTipFactory.FromCard<YachiyoUmbrellaSlash>()
		};
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoGuidePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
	}

	/// <summary>升级：添加保留。</summary>

	/// <summary>升级：添加【保留】。</summary>
	protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}
