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

/// 鲤游（罕见 · 1 费 · 攻击）：对所有敌人造成{Damage:diff()}点伤害{Hits:diff()}次。
/// 若拥有{协作}，在造成伤害前先给予所有敌人{VulnerablePower:diff()}层{易伤}。
/// 升级：次数 2→3、易伤 1→2（伤害不变）。
public sealed class YachiyoKoiSwim() : YachiyoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
	private const string HitsKey = "Hits";

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
			HoverTipFactory.FromPower<VulnerablePower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(3, ValueProp.Move),
		new DynamicVar(HitsKey, 2m),
		new PowerVar<VulnerablePower>(1m)
	];

	/// <summary>拥有协作（层数 &gt; 0）。</summary>
	private bool HasCollaboration
		=> Owner?.Creature?.GetPower<YachiyoCollaborationPower>() is { Amount: > 0 };

	/// <summary>金光 = 拥有协作，易伤会生效。</summary>
	protected override bool ShouldGlowGoldInternal => HasCollaboration;

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (Owner.Creature.CombatState is not { } combatState)
			return;

		// 若拥有协作：先给易伤
		if (HasCollaboration)
		{
			int stacks = DynamicVars[nameof(VulnerablePower)].IntValue;
			await PowerCmd.Apply<VulnerablePower>(choiceContext, combatState.HittableEnemies.ToList(),
				stacks, Owner.Creature, this);
		}

		// 再造成伤害
		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.TargetingAllOpponents(combatState)
			.WithHitCount((int)DynamicVars[HitsKey].BaseValue)
			.Execute(choiceContext);
	}

	/// <summary>升级：次数 2→3、易伤 1→2（伤害不变）。</summary>
	protected override void OnUpgrade()
	{
		DynamicVars[HitsKey].UpgradeValueBy(1m);
		DynamicVars[nameof(VulnerablePower)].UpgradeValueBy(1m);
	}
}
