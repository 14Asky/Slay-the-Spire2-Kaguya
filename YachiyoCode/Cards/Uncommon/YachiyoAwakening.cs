using System;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.CardSelection;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 梦醒时分（罕见 · 0 费 · 技能）：退出当前形态。获得{Block:diff()}点格挡，消耗1张牌，然后解除自身{Cleanse:diff()}层负面效果。
/// 升级：净化层数 1 → 2。
public sealed class YachiyoAwakening() : YachiyoCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	/// <summary>Cleanse 同时控制「消耗张数」与「解除负面层数」。</summary>
	protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Cleanse", 1m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 1) 退出当前形态（回到日常）
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Daily, this);

		// 2) 消耗 N 张手牌：玩家选择（N = Cleanse，升级后 2）
		//    对齐官方「燃烧契约」：filter 传 null，状态牌也能选
		int cleanse = (int)DynamicVars["Cleanse"].BaseValue;

		int handCount = PileType.Hand.GetPile(Owner).Cards.Count;
		int take = Math.Min(cleanse, handCount);

		if (take > 0)
		{
			List<CardModel> discarded = (await CardSelectCmd.FromHand(
					choiceContext, Owner,
					new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, take),
					null,
					this))
				.ToList();

			foreach (CardModel card in discarded)
				await CardCmd.Exhaust(choiceContext, card);
		}

		// 3) 获得 N 层旋律
		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature, cleanse, Owner.Creature, this);

		// 4) 解除 N 层负面
		for (int i = 0; i < cleanse; i++)
		{
			PowerModel? debuff = Owner.Creature.Powers
				.FirstOrDefault(p => p.TypeForCurrentAmount == PowerType.Debuff && p.Amount > 0m);

			if (debuff == null)
				break;

			await PowerCmd.ModifyAmount(choiceContext, debuff, -1m, Owner.Creature, this);
		}

	}

	/// <summary>升级：Cleanse 1 → 2（消耗 2 张、解除 2 层）。</summary>
	protected override void OnUpgrade() => DynamicVars["Cleanse"].UpgradeValueBy(1m);
}
