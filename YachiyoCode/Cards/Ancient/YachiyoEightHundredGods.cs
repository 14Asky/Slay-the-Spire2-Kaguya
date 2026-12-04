using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Ancient;

/// 八百代神明（先古 · 1 费 · 能力）：回合开始时获得等同于当前回合数的旋律，并随机将1张记忆牌加入手牌，本回合可免费打出。
/// 升级：追加固有。
public sealed class YachiyoEightHundredGods() : YachiyoCard(1, CardType.Power, CardRarity.Ancient, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromPower<YachiyoMemoryGiftPower>()
		};
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 只有持续效果：回合开始时给「当前回合数」旋律 + 随机记忆牌（张数 = 层数）
		await PowerCmd.Apply<YachiyoMemoryGiftPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
	}

	/// <summary>升级：添加【固有】。</summary>
	protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
