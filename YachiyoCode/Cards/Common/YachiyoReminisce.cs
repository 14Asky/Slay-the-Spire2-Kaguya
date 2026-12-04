using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Cards.Common;

/// 追忆（普通 · 1 费 · 攻击）：造成{Damage:diff()}点伤害。随机查看抽牌堆中的3张牌并选择1张加入手牌；若它是残响，则将其打出。
/// 升级：伤害 7 → 10（费用不变）。
public sealed class YachiyoReminisce() : YachiyoCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
	/// <summary>【记忆】：打出后生成残响复制。</summary>
	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	private const int LookCount = 3;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

		List<CardModel> draw = PileType.Draw.GetPile(Owner).Cards.ToList();
		if (draw.Count == 0)
			return;

		// 随机取 3 张查看
		// 联机必须用确定性 RNG，否则两端随机结果不同 → StateDivergence
		List<CardModel> options = draw.StableShuffle(Owner.RunState.Rng.CombatCardSelection).Take(LookCount).ToList();

		CardModel? picked = await CardSelectCmd.FromChooseACardScreen(
			choiceContext, options, Owner, canSkip: true);

		if (picked == null)
			return;

		await CardPileCmd.Add(picked, PileType.Hand, CardPilePosition.Top, null, false);

		if (picked.Keywords.Contains(YachiyoKeywords.Echo))
			await CardCmd.AutoPlay(choiceContext, picked, null);
	}

	/// <summary>升级：伤害 7 → 10（不减费）。</summary>
	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
