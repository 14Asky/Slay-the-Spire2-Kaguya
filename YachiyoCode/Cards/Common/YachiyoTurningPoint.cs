using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 转机（普通 · 1 费 · 技能）：获得{Block:diff()}点格挡，获得{YachiyoCollaborationPower:diff()}层{协作}。
/// 升级：格挡 7→8、协作 2→3。
public sealed class YachiyoTurningPoint() : YachiyoCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[] { HoverTipFactory.FromPower<YachiyoCollaborationPower>() };
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(7, ValueProp.Move),
		new PowerVar<YachiyoCollaborationPower>(2m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 技能牌不触发协作减半，可以直接在这里给协作
		await CommonActions.CardBlock(this, cardPlay);

		await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoCollaborationPower)].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：格挡 7 → 8，协作 2 → 3。</summary>
	protected override void OnUpgrade()
	{
		DynamicVars.Block.UpgradeValueBy(1m);
		DynamicVars[nameof(YachiyoCollaborationPower)].UpgradeValueBy(1m);
	}
}
