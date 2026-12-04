using System.Collections.Generic;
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

/// 穿刺（罕见 · 2 费 · 攻击）：移除目标的全部格挡，造成{Damage:diff()}点伤害，
/// 并给予{VulnerablePower:diff()}层易伤和{WeakPower:diff()}层虚弱。
/// 升级：伤害 +3。
public sealed class YachiyoPierce() : YachiyoCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<VulnerablePower>(),
			HoverTipFactory.FromPower<WeakPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(12, ValueProp.Move),
		new PowerVar<VulnerablePower>(2m),
		new PowerVar<WeakPower>(2m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (cardPlay.Target is { } target && target.Block > 0m)
			target.LoseBlockInternal(target.Block);

		await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

		if (cardPlay.Target is not { IsAlive: true } hit)
			return;

		await PowerCmd.Apply<VulnerablePower>(choiceContext, hit,
			DynamicVars[nameof(VulnerablePower)].BaseValue, Owner.Creature, this);

		await PowerCmd.Apply<WeakPower>(choiceContext, hit,
			DynamicVars[nameof(WeakPower)].BaseValue, Owner.Creature, this);
	}

	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
