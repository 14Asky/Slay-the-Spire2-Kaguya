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

namespace Yachiyo.Cards.Common;

/// 鱼游（普通 · 1 费 · 攻击）：造成{Damage:diff()}点伤害{Hits:diff()}次。
/// 打出时最多消耗2层{协作}，打出后获得{MelodyGain:diff()}层{旋律}和{CollabGain:diff()}层{协作}。
/// 升级：伤害 1→2、旋律 1→2、协作 1→2。
public sealed class YachiyoFishSurge() : YachiyoCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
	private const string HitsKey = "Hits";
	private const string MelodyKey = "MelodyGain";
	private const string CollabKey = "CollabGain";

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromPower<YachiyoCollaborationPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(1, ValueProp.Move),
		new DynamicVar(HitsKey, 3m),
		new DynamicVar(MelodyKey, 1m),
		new DynamicVar(CollabKey, 1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 打出时最多消耗 2 层协作
		await YachiyoCollaborationPower.Spend(choiceContext, Owner.Creature, 2m);

		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.WithHitCount((int)DynamicVars[HitsKey].BaseValue)
			.Targeting(cardPlay.Target ?? Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault())
			.Execute(choiceContext);
	}

	/// <summary>打出后（协作减半之后）再给旋律与协作，避免被本牌自己的减半吃掉。</summary>
	public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayedLate(choiceContext, cardPlay);

		if (!ReferenceEquals(cardPlay.Card, this) || Owner?.Creature == null)
			return;

		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[MelodyKey].BaseValue, Owner.Creature, this);

		await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, Owner.Creature,
			DynamicVars[CollabKey].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：伤害 1→2、旋律 1→2、协作 1→2。</summary>
	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(1m);
		DynamicVars[MelodyKey].UpgradeValueBy(1m);
		DynamicVars[CollabKey].UpgradeValueBy(1m);
	}
}
