using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Cards.Token;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 该睡觉了（普通 · 2 费 · 技能）：退出当前形态，获得{Block:diff()}点格挡，将{NoteCount:diff()}张余韵加入抽牌堆。
/// 升级：格挡 13 → 16；余韵 1 → 2 张。
public sealed class YachiyoHibernate() : YachiyoCard(2, CardType.Skill, CardRarity.Common, TargetType.Self)
{
	private const string NoteCountKey = "NoteCount";

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoFormPower>(),
			HoverTipFactory.FromCard<YachiyoLingeringNote>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Daily;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(13, ValueProp.Move),
		new DynamicVar(NoteCountKey, 1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Daily, this);
		await CommonActions.CardBlock(this, cardPlay);

		if (CombatState is not { } combatState)
			return;

		List<CardModel> notes = [];
		for (int i = 0; i < (int)DynamicVars[NoteCountKey].BaseValue; i++)
			notes.Add(combatState.CreateCard<YachiyoLingeringNote>(Owner));

		if (notes.Count == 0)
			return;

		IReadOnlyList<CardPileAddResult> results = await CardPileCmd.AddGeneratedCardsToCombat(
			notes, PileType.Draw, Owner, CardPilePosition.Random);

		if (LocalContext.IsMe(Owner))
			CardCmd.PreviewCardPileAdd(results);
	}


	/// <summary>升级：格挡 13 → 16。余韵张数不变（仍是 1 张）。</summary>
	protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);
}
