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

/// 余音形态（稀有 · 3 费 · 能力 · 虚无）：
/// 每回合第一次打出的第 3 张牌，获得该牌的 1 张「残响」复制并免费打出。
/// 可叠层：打出 2 张 → 第 3 张牌获得 2 张残响复制。
/// 升级：去除虚无。
public sealed class YachiyoEchoForm() : YachiyoCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
	/// <summary>基础带【虚无】，升级后由 OnUpgrade 去除。</summary>
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoEchoFormPower>(),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<YachiyoEchoFormPower>(1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoEchoFormPower>(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoEchoFormPower)].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：去除【虚无】。</summary>
	protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Ethereal);
}
