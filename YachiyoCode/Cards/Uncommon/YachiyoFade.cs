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
using MegaCrit.Sts2.Core.Models.Powers;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 消逝（罕见 · 1 费 · 技能）：选择并消耗抽牌堆中的{Cards:diff()}张牌，获得{DexterityPower:diff()}点敏捷。
/// 升级：敏捷 +1。
public sealed class YachiyoFade() : YachiyoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo),
			HoverTipFactory.FromPower<DexterityPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new CardsVar(2),
		new PowerVar<DexterityPower>(2m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 一次性选 2 张（不足 2 张就选现有的），且只显示残响
		List<CardModel> picked = (await CardSelectCmd.FromCombatPile(
			choiceContext,
			PileType.Draw.GetPile(Owner),
			Owner,
			new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars.Cards.IntValue))).ToList();

		foreach (CardModel card in picked)
			await CardCmd.Exhaust(choiceContext, card);

		await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature,
			DynamicVars[nameof(DexterityPower)].BaseValue, Owner.Creature, this);
	}

	protected override void OnUpgrade() => DynamicVars[nameof(DexterityPower)].UpgradeValueBy(1m);
}
