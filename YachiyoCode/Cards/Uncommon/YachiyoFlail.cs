using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 奇袭（罕见 · 1 费 · 攻击）：造成{Damage:diff()}点伤害2次。
/// 每造成 1 次未被格挡的伤害，获得 1 层协作。作战形态下，额外命中{ExtraHits:diff()}次。
/// 升级：作战形态额外命中 1 → 2 次。
public sealed class YachiyoFlail() : YachiyoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
	private const string ExtraHitsKey = "ExtraHits";
	private const int BaseHits = 2;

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
		new DamageVar(4, ValueProp.Move),
		new DynamicVar(ExtraHitsKey, 1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		Creature? target = cardPlay.Target
			?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault();

		int hits = BaseHits + (CurrentForm == YachiyoFormPower.Form.Battle
			? (int)DynamicVars[ExtraHitsKey].BaseValue
			: 0);

		for (int i = 0; i < hits; i++)
		{
			if (target is not { IsAlive: true })
				break;

			int hpBefore = target.CurrentHp;

			await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

			// 只有真正掉血（未被格挡）的命中才给协作
			if (target.CurrentHp < hpBefore)
				await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
		}
	}

	/// <summary>金光 = 作战形态的额外命中生效。</summary>
	protected override bool ShouldGlowGoldInternal
		=> Owner?.Creature != null && CurrentForm == YachiyoFormPower.Form.Battle;

	/// <summary>升级：作战形态额外命中 1 → 2 次。</summary>
	protected override void OnUpgrade() => DynamicVars[ExtraHitsKey].UpgradeValueBy(1m);
}
