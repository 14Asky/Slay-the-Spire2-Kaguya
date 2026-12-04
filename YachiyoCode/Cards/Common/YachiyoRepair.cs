using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;
using System.Linq;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Cards.Common;

/// 维修（普通 · 1 费 · 技能）：获得{Block:diff()}点格挡。消耗1张牌，获得{YachiyoMelodyPower:diff()}层旋律。
/// 升级：格挡 +2。
public sealed class YachiyoRepair() : YachiyoCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
	/// <summary>基础带【消耗】；升级后由 OnUpgrade 去除。</summary>
	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];


	protected override void OnUpgrade()
	{
		DynamicVars.Block.UpgradeValueBy(2m);
		RemoveKeyword(CardKeyword.Exhaust);
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(7, ValueProp.Move),
		new PowerVar<YachiyoMelodyPower>(1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardBlock(this, cardPlay);

		// 与官方「燃烧契约」一致：弹选择框让玩家挑一张手牌消耗（filter 为 null，状态牌也能选）
		CardModel? picked = (await CardSelectCmd.FromHand(
				choiceContext, Owner,
				new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
				null,
				this))
			.FirstOrDefault();

		if (picked == null)
			return;

		// 用 CardCmd.Exhaust 才能触发消耗相关的钩子（含「休止」等）
		await CardCmd.Exhaust(choiceContext, picked);

		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);
	}

}
