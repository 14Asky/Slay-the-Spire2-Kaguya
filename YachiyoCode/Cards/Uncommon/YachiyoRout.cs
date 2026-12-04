using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 首胜（罕见 · 2 费 · 攻击）：造成{Damage:diff()}点伤害2次，给予{VulnerablePower:diff()}层易伤。
/// 若在非作战形态下打出，进入作战形态，获得 2 层协作。
/// 升级：伤害 6 → 8。
public sealed class YachiyoRout() : YachiyoCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
	private const int Hits = 2;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<VulnerablePower>(),
			HoverTipFactory.FromPower<YachiyoBattleFormPower>(),
			HoverTipFactory.FromPower<YachiyoCollaborationPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Battle;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(6, ValueProp.Move),
		new PowerVar<VulnerablePower>(2m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.WithHitCount(Hits)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);

		if (cardPlay.Target is { IsAlive: true } target)
			await PowerCmd.Apply<VulnerablePower>(choiceContext, target,
				DynamicVars[nameof(VulnerablePower)].BaseValue, Owner.Creature, this);

		// 非作战形态：进入作战形态，并获得 2 层协作
		if (CurrentForm != YachiyoFormPower.Form.Battle)
		{
			await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Battle, this);
			await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, Owner.Creature, 2m, Owner.Creature, this);
		}
	}

	/// <summary>升级：伤害 6 → 8（易伤与协作不变）。</summary>
	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m);
}
