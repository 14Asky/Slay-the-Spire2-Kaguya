using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Context;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 音律联觉（稀有 · 1 费 · 技能）：所有玩家的抽牌堆各加入2张余韵。
/// 升级：费用 -1。
public sealed class YachiyoSympathy() : YachiyoCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
	/// <summary>仅多人模式可用：单机时由引擎（IsAllowedInRun）从卡池/奖励中剔除。</summary>
	public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

	private const string CountKey = "Count";

	/// <summary>消耗（升级后也保留，升级改为减费用）。</summary>
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return [HoverTipFactory.FromCard<Token.YachiyoLingeringNote>()];
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(CountKey, 2m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (CombatState is not { } combatState)
			return;

		int count = (int)DynamicVars[CountKey].BaseValue;

		// 施法动画（对齐官方 GlimpseBeyond）
		await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

		IEnumerable<Creature> allies = combatState.GetTeammatesOf(Owner.Creature)
			.Where(c => c != null && c.IsAlive && c.IsPlayer);

		foreach (Creature ally in allies)
		{
			// 批量创建 → 批量入场 → 只给「本人」显示入堆预览动画
			List<CardModel> notes = [];
			for (int i = 0; i < count; i++)
				notes.Add(combatState.CreateCard<Token.YachiyoLingeringNote>(ally.Player));

			IReadOnlyList<CardPileAddResult> results = await CardPileCmd.AddGeneratedCardsToCombat(
				notes, PileType.Draw, Owner, CardPilePosition.Random);

			if (LocalContext.IsMe(ally))
				CardCmd.PreviewCardPileAdd(results);
		}
	}

	/// <summary>升级：费用 -1（1 → 0），「消耗」保留。</summary>
	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

}
