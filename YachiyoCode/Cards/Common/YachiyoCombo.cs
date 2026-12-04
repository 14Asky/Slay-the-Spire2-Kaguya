using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 登场（普通 · 1 费 · 攻击）：进入作战形态，造成{Damage:diff()}点伤害。
/// 升级：伤害 7 → 8；易伤 1 → 2。
public sealed class YachiyoCombo() : YachiyoCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(7, ValueProp.Move),
		new PowerVar<VulnerablePower>(1m)
	];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBattleFormPower>(),
			HoverTipFactory.FromPower<VulnerablePower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Battle;

	public override List<CardKeyword> CanonicalKeywords => [];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 先进入作战形态（若已在则不变），再造成伤害
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Battle, this);

		await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

		if (cardPlay.Target is { IsAlive: true } target)
			await PowerCmd.Apply<VulnerablePower>(choiceContext, target,
				DynamicVars[nameof(VulnerablePower)].BaseValue, Owner.Creature, this);
	}


	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(1m);                              // 7 → 8
		DynamicVars[nameof(VulnerablePower)].UpgradeValueBy(1m);            // 1 → 2
	}
}
