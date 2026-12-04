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

namespace Yachiyo.Cards.Rare;

/// 飞扑（稀有 · 0 费 · 攻击）：进入作战形态，造成{Damage:diff()}点伤害，给予{VulnerablePower:diff()}层易伤。
/// 回合开始时，若你处于作战形态，将此牌移回手牌。
/// 升级：伤害 6 → 9；易伤 1 → 2。
public sealed class YachiyoMarch() : YachiyoCard(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
	/// <summary>
	/// 本牌打出后不消耗协作：攻击牌默认会在结算完把协作层数减半，
	/// 飞扑覆写为 true 跳过这一步；协作提供的伤害加成仍然全额生效。
	/// </summary>
	public override bool SkipsCollaborationSpend => true;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBattleFormPower>(),
			HoverTipFactory.FromPower<YachiyoCollaborationPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(4, ValueProp.Move),
		new PowerVar<YachiyoCollaborationPower>(2m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);

		await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoCollaborationPower)].BaseValue, Owner.Creature, this);
	}

	/// <summary>回合开始：作战形态下自回手牌。</summary>
	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext,
		MegaCrit.Sts2.Core.Entities.Players.Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);
		if (player != Owner) return;
		if (YachiyoFormPower.GetForm(Owner.Creature) != YachiyoFormPower.Form.Battle) return;
		if (PileType.Draw.GetPile(Owner).Cards.Contains(this) || PileType.Discard.GetPile(Owner).Cards.Contains(this))
			await CardPileCmd.Add(this, PileType.Hand, CardPilePosition.Top, null, false);
	}

	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(1m);                      // 4 → 5
		DynamicVars[nameof(YachiyoCollaborationPower)].UpgradeValueBy(1m);   // 2 → 3
	}
}
