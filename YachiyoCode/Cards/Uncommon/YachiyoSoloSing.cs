using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Cards.Token;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 漫步（罕见 · 2 费 · 攻击）：对所有敌人造成{Damage:diff()}点伤害2次，消耗{MelodyCost:diff()}层旋律，将{NoteCount:diff()}张余韵加入手牌。
/// 升级：消耗 1 → 2 层旋律；余韵 1 → 2 张（伤害不变）。
public sealed class YachiyoSoloSing() : YachiyoCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
	/// <summary>【记忆】：打出后生成残响复制。</summary>
	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	private const string MelodyCostKey = "MelodyCost";
	private const string NoteCountKey = "NoteCount";
	private const int Hits = 2;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromCard<YachiyoLingeringNote>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(6, ValueProp.Move),
		new DynamicVar(MelodyCostKey, 1m),
		new DynamicVar(NoteCountKey, 1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (Owner.Creature.CombatState is not { } combatState)
			return;

		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.TargetingAllOpponents(combatState)
			.WithHitCount(Hits)
			.Execute(choiceContext);

		// 消耗旋律（不足则扣到 0 为止）
		int wantSpend = (int)DynamicVars[MelodyCostKey].BaseValue;
		int available = (int)YachiyoMelodyPower.GetTotal(Owner.Creature);
		int spend = Math.Min(wantSpend, available);

		if (spend > 0 && Owner.Creature.GetPower<YachiyoMelodyPower>() is { } melody)
			await PowerCmd.ModifyAmount(choiceContext, melody, -spend, Owner.Creature, this);

		// 余韵加入手牌
		int count = (int)DynamicVars[NoteCountKey].BaseValue;
		List<CardModel> notes = [];
		for (int i = 0; i < count; i++)
		{
			if (combatState.CreateCard<YachiyoLingeringNote>(Owner) is { } note)
				notes.Add(note);
		}

		if (notes.Count > 0)
			await CardPileCmd.AddGeneratedCardsToCombat(notes, PileType.Hand, Owner, CardPilePosition.Top);
	}

	protected override void OnUpgrade()
	{
		DynamicVars[MelodyCostKey].UpgradeValueBy(1m);   // 1 → 2
		DynamicVars[NoteCountKey].UpgradeValueBy(1m);    // 1 → 2
		// 伤害与段数不变
	}
}
