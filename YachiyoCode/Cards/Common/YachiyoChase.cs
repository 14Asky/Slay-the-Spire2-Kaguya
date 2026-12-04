using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 追击（普通 · 1 费 · 攻击）：造成{Damage:diff()}点伤害。
/// 若本回合上1张打出的是攻击牌，此牌额外打出1次。打出后进入[gold]作战形态[/gold]。
/// 升级：伤害 8 → 10。
public sealed class YachiyoChase() : YachiyoCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBattleFormPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Battle;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

		// 打出后进入作战形态
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Battle, this);
	}

	/// <summary>本回合上一张打出的是攻击牌 → 本牌额外打出一次。</summary>
	/// <remarks>
	/// **不要求当前已在作战形态**（卡自己会带你进作战），否则「第一张追击」永远无法触发。
	/// </remarks>
	private bool CanExtraPlay
		=> Owner?.Creature != null && YachiyoFormPower.LastWasAttack(Owner.Creature);

	protected override bool ShouldGlowGoldInternal => CanExtraPlay;

	public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
	{
		if (card != this)
			return playCount;

		return CanExtraPlay ? playCount + 1 : playCount;
	}


	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m);   // 8 → 10
}
