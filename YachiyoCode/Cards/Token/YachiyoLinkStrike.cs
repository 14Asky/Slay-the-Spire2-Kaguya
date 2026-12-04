using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Token;

/// 连携（衍生 · 1 费 · 攻击）：造成{Damage:diff()}点伤害{Hits}次。本牌打出不消耗{协作}。
/// 退出当前形态，进入作战形态。消耗。
/// 升级：段数 3 → 4（伤害不变，仍为 4）。
[Pool(typeof(TokenCardPool))]
public sealed class YachiyoLinkStrike() : YachiyoCard(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
	/// <summary>本牌打出不消耗协作（协作的伤害加成照常生效）。</summary>
	public override bool SkipsCollaborationSpend => true;

	private int Hits => IsUpgraded ? 4 : 3;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBattleFormPower>(),
			HoverTipFactory.FromPower<YachiyoCollaborationPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Battle;

	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		for (int i = 0; i < Hits; i++)
		{
			if (cardPlay.Target is not { IsAlive: true })
				break;

			await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);
		}

		// 与「休止」同一套语义：先退出到日常形态，再进入作战形态，确保重新触发进入奖励
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Daily, this);
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Battle, this);
	}
}
