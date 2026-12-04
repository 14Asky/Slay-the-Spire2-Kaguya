using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Cards.Token;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 鼓劲（罕见 · 1 费 · 能力）：每回合开始时，若你不处于{作战形态}，则将一张{伞切}加入手牌。
/// 升级：添加【固有】。
public sealed class YachiyoPractice() : YachiyoCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoCheerPower>(),
			HoverTipFactory.FromCard<YachiyoUmbrellaSlash>(),
		};
	}



	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<YachiyoCheerPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
	}

	/// <summary>升级：添加【固有】。</summary>
	protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
