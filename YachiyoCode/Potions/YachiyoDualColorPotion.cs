using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Powers;

namespace Yachiyo.Potions;

/// <summary>
/// 双色药水（普通）：为一个友方角色获得 15 层[blue]协作[/blue]。
/// 官方已改为药水可指定友方 —— 用 <see cref="TargetType.AnyPlayer"/> + <see cref="PotionModel.AssertValidForTargetedPotion"/>。
/// </summary>
public sealed class YachiyoDualColorPotion : YachiyoPotions
{
	public const decimal CollaborationAmount = 15m;

	public override PotionRarity Rarity => PotionRarity.Common;

	public override PotionUsage Usage => PotionUsage.CombatOnly;

	public override TargetType TargetType => TargetType.AnyPlayer;

	public override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
	];

	protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
	{
		PotionModel.AssertValidForTargetedPotion(target);

		await PowerCmd.Apply<YachiyoCollaborationPower>(
			choiceContext, target!, CollaborationAmount, target, null);
	}
}
