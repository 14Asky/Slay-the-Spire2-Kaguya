using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 潮音（罕见 · 1 费 · 技能）：进入歌姬形态，将1张音符舞洗入抽牌堆，下个回合开始时，{Energy:energyIcons()}。
/// 升级：能量 +1。
public sealed class YachiyoTideSound() : YachiyoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoSongFormPower>(),
			HoverTipFactory.FromPower<EnergyNextTurnPower>(),
			HoverTipFactory.FromCard<Token.YachiyoNoteDance>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Song, this);

		if (CombatState?.CreateCard<Token.YachiyoNoteDance>(Owner) is { } dance)
		{
			if (Owner.Creature.GetPower<YachiyoPracticePower>() != null)
				CardCmd.Upgrade(dance);

			CardPileAddResult tideResult = await CardPileCmd.AddGeneratedCardToCombat(dance, PileType.Draw, Owner, CardPilePosition.Random);
			CardCmd.PreviewCardPileAdd(tideResult);
		}

		// 下回合开始额外能量
		await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature,
			DynamicVars.Energy.BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：下回合能量 2 → 3（费用不变）。</summary>
	protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1m);
}
