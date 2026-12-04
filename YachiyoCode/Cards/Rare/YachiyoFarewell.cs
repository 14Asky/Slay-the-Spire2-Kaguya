using MegaCrit.Sts2.Core.Models;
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

/// 告别（稀有 · 1 费 · 技能）：进入歌姬形态，消耗你所有的旋律。每消耗2层旋律，打出你抽牌堆顶部的1张牌。
/// 升级：费用 -1。
public sealed class YachiyoFarewell() : YachiyoCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
	protected override FormTip ShowFormTips => FormTip.Song;

	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return
		[
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromPower<YachiyoSongFormPower>()
		];
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Song, this);

		int total = (int)YachiyoMelodyPower.GetTotal(Owner.Creature);
		int plays = total / 2;
		if (plays <= 0)
			return;

		await YachiyoMelodyPower.ConsumeAll(choiceContext, Owner.Creature);

		for (int i = 0; i < plays; i++)
		{
			CardModel? top = PileType.Draw.GetPile(Owner).Cards.FirstOrDefault();
			if (top == null)
			{
				// 抽牌堆空：把弃牌堆洗回来（官方「倾泻」同款兜底）
				await CardPileCmd.Shuffle(choiceContext, Owner);
				top = PileType.Draw.GetPile(Owner).Cards.FirstOrDefault();
			}
			if (top == null)
				break;

			await CardCmd.AutoPlay(choiceContext, top, null);
		}
	}


	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

}
