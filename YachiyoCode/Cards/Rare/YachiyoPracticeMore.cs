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
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 勤加练习（稀有 · 2 费 · 能力）：音符舞获得升级，且每段伤害 +{Bonus:diff()}。
/// 升级：加成 +1（3→4），费用 -1。
public sealed class YachiyoPracticeMore() : YachiyoCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
	private const string BonusKey = "Bonus";

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[] { HoverTipFactory.FromCard<Token.YachiyoNoteDance>() };
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(BonusKey, 3m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 1) 已有的音符舞全部升级：用 PlayerCombatState.AllCards（官方 Claw 同款），
		//    覆盖手牌/抽牌堆/弃牌堆/消耗堆/Play 区，避免漏掉正在打出或已进消耗堆的音符舞。
		if (Owner.PlayerCombatState is { } pcs)
		{
			foreach (CardModel card in pcs.AllCards.ToList())
			{
				if (card is Token.YachiyoNoteDance && !card.IsUpgraded)
					CardCmd.Upgrade(card);
			}
		}

		// 2) 之后生成的音符舞也自动升级；同时每段伤害 +Bonus（走伤害钩子，卡面与结算一致）
		await PowerCmd.Apply<YachiyoPracticePower>(choiceContext, Owner.Creature,
			DynamicVars[BonusKey].BaseValue, Owner.Creature, this);
	}

	protected override void OnUpgrade()
	{
		DynamicVars[BonusKey].UpgradeValueBy(1m);   // 3 → 4
		EnergyCost.UpgradeBy(-1);
	}
}
