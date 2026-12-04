using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 碎片（稀有 · 0 费 · 攻击）：造成{Damage:diff()}点伤害。碎片·记忆：所有碎片伤害增加{ShardGain:diff()}；碎片·残响：生成1张碎片加入手牌。
/// 升级：伤害 +1；碎片加伤 +1。
public sealed class YachiyoShard() : YachiyoCard(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
	private const string GainKey = "ShardGain";

	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(4, ValueProp.Move),
		new DynamicVar(GainKey, 2m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 卡面值已经含之前叠上去的强化，直接打
		await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

		// 碎片·记忆：本场所有碎片 +gain（Power 记账 + 现有碎片卡面同步上涨）
		if (Keywords.Contains(YachiyoKeywords.Memory) && !Keywords.Contains(YachiyoKeywords.Echo))
		{
			decimal gain = DynamicVars[GainKey].BaseValue;

			await PowerCmd.Apply<YachiyoShardPower>(choiceContext, Owner.Creature, gain, Owner.Creature, this);

			foreach (YachiyoShard shard in Owner.PlayerCombatState.AllCards.OfType<YachiyoShard>())
			{
				if (!ReferenceEquals(shard, this))
					shard.DynamicVars.Damage.BaseValue += gain;
			}
		}

		// 碎片·残响：生成一张碎片加入手牌
		if (Keywords.Contains(YachiyoKeywords.Echo)
			&& CombatState?.CreateCard<YachiyoShard>(Owner) is { } copy)
		{
			// 升级版碎片生成的也是升级版
			if (IsUpgraded)
				CardCmd.Upgrade(copy);

			ApplyPersistentBuffs(copy);
			await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner);
		}
	}

	/// <summary>
	/// 新生成的碎片（含记忆残响复制体）继承本场已经叠起来的强化。
	/// 用「基础值 + 当前总加成」绝对赋值 —— 复制体本身可能已带了母牌的成长，直接累加会重复计算。
	/// </summary>
	protected override void ApplyPersistentBuffs(CardModel card)
	{
		if (card is not YachiyoShard shard)
			return;

		decimal baseDamage = shard.IsUpgraded ? 6m : 5m;
		shard.DynamicVars.Damage.BaseValue = baseDamage + YachiyoShardPower.GetBonus(Owner.Creature);
	}

	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(1m);   // 4 → 5
		DynamicVars[GainKey].UpgradeValueBy(1m); // 2 → 3
	}
}
