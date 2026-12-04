using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Rare;

/// 梦的旋律（稀有 · X 费 · 技能）：获得X层旋律和协作，并使你下1张音符舞可以免费打出。
/// 升级：—。
public sealed class YachiyoDreamMelody() : YachiyoCard(-1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
	protected override bool HasEnergyCostX => true;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
			HoverTipFactory.FromCard<Token.YachiyoNoteDance>()
		};
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		int x = ResolveEnergyXValue();
		if (IsUpgraded)
			x++;

		if (x > 0)
		{
			await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature, x, Owner.Creature, this);
			await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, Owner.Creature, x, Owner.Creature, this);
		}

		await PowerCmd.Apply<YachiyoFreeNotePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
	}
}
