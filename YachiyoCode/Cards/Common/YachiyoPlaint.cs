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

namespace Yachiyo.Cards.Common;

/// 哭诉（普通 · 1 费 · 攻击）：对所有敌人造成{Damage:diff()}点伤害，并给予{WeakPower:diff()}层虚弱。
/// 升级：伤害 +1；虚弱 +1。
public sealed class YachiyoPlaint() : YachiyoCard(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
{
	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo),
			HoverTipFactory.FromPower<WeakPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(8, ValueProp.Move),
		new PowerVar<WeakPower>(1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (Owner.Creature.CombatState is not { } combatState)
			return;

		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.TargetingAllOpponents(combatState)
			.Execute(choiceContext);

		foreach (var enemy in combatState.HittableEnemies.Where(e => e.IsAlive).ToList())
			await PowerCmd.Apply<WeakPower>(choiceContext, enemy,
				DynamicVars[nameof(WeakPower)].BaseValue, Owner.Creature, this);
	}

	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(1m);
		DynamicVars[nameof(WeakPower)].UpgradeValueBy(1m);
	}
}
