using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 勉力（普通 · 2 费 · 攻击）：造成{Damage:diff()}点伤害。
/// [gold]作战形态[/gold]下，打出后退出当前形态并获得{YachiyoCollaborationPower:diff()}层协作。
/// 升级：伤害 16 → 21；协作 4 → 5。
public sealed class YachiyoStrain() : YachiyoCard(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBattleFormPower>(),
			HoverTipFactory.FromPower<YachiyoCollaborationPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Battle;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(12, ValueProp.Move),
		new PowerVar<YachiyoCollaborationPower>(2m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 作战形态下造成伤害 2 次，否则 1 次
		int hits = InBattleForm ? 2 : 1;
		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.WithHitCount(hits)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);

		// 作战形态下：打出后退出形态
		if (InBattleForm)
			await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Daily, this);

		// 协作：无论什么形态都给（此时若刚退出作战形态，就不会被攻击牌减半）
		await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoCollaborationPower)].BaseValue, Owner.Creature, this);
	}

	/// <summary>当前是否处于作战形态（决定伤害次数与是否退出形态）。</summary>
	private bool InBattleForm
		=> Owner?.Creature != null && CurrentForm == YachiyoFormPower.Form.Battle;

	/// <summary>金光 = 作战形态，双倍伤害与退出形态会生效。</summary>
	protected override bool ShouldGlowGoldInternal => InBattleForm;

	/// <summary>升级：伤害 12 → 15（协作层数不变，仍为 2）。</summary>
	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
