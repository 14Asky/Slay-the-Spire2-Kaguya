using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 盛大开演（稀有 · 1 费 · 攻击）：获得{MelodyGain:diff()}层旋律，获得{Block:diff()}点格挡，
/// 造成{Damage:diff()}点伤害。本场战斗内无法从盛大开演以外的牌中获得旋律。
/// 升级：伤害 +2；格挡 +2；旋律 +2。
public sealed class YachiyoGrandOpus() : YachiyoCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(6, ValueProp.Move),
		new BlockVar(6, ValueProp.Move),
		new DynamicVar("MelodyGain", 6m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 先给旋律再封锁（本场不能从别的牌获得旋律）
		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars["MelodyGain"].BaseValue, Owner.Creature, this);

		await CommonActions.CardBlock(this, cardPlay);

		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);

		await PowerCmd.Apply<YachiyoNoMelodyPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
	}

	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(2m);
		DynamicVars.Block.UpgradeValueBy(2m);
		DynamicVars["MelodyGain"].UpgradeValueBy(2m);
	}
}
