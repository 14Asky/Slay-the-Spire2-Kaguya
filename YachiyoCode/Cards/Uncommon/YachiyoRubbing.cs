using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yachiyo.Cards.Uncommon;

/// 拓印（罕见 · 0 费 · 技能）：选择 1 张非【拓印】的{记忆}牌，获得其复制。
/// 抽 1 张牌；若抽到{记忆}或{残响}，获得{Block:diff()}点格挡。{记忆}。
/// 升级：格挡 3 → 5。
public sealed class YachiyoRubbing() : YachiyoCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(3, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// ── ① 先复制：选 1 张「非拓印」的记忆牌 ──
		static bool IsCopyableMemory(CardModel c)
			=> c.Keywords.Contains(YachiyoKeywords.Memory) && c is not YachiyoRubbing;

		if (PileType.Hand.GetPile(Owner).Cards.Any(IsCopyableMemory))
		{
			CardModel? picked = (await CardSelectCmd.FromHand(
				choiceContext,
				Owner,
				new CardSelectorPrefs(SelectionScreenPrompt, 1),
				IsCopyableMemory,
				this)).FirstOrDefault();

			if (picked != null)
			{
				CardModel copy = picked.CreateClone();
				await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner, CardPilePosition.Top);
			}
		}

		// ── ② 再抽牌 ──
		List<CardModel> drawn = (await CardPileCmd.Draw(choiceContext, 1, Owner)).ToList();

		// ── ③ 抽到记忆 / 残响才给格挡（对齐官方「逃脱计划」的判定顺序）──
		bool hit = drawn.Any(c => c.Keywords.Contains(YachiyoKeywords.Memory)
							   || c.Keywords.Contains(YachiyoKeywords.Echo));

		if (hit)
			await CommonActions.CardBlock(this, cardPlay);
	}

	/// <summary>升级：格挡 3 → 5。</summary>
	protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2m);
}
