using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Yachiyo.Powers;

namespace Yachiyo.Relics;

/// 转调谱（稀有）：回合开始时，若旋律或协作低于 8 层，把两者都补到至少 8 层。
/// <para>
/// 旋律走 <see cref="YachiyoMelodyPower.AddRaw"/>：不按形态换算，也不会触发余音形态的转化，
/// 避免「补旋律 → 余音又产协作」的联动把遗物强度再翻一倍。
/// </para>
public sealed class YachiyoTransposeScore : YachiyoRelics
{
	/// <summary>每回合开始时补齐到的下限。</summary>
	public const decimal MinimumLayers = 8m;

	public override RelicRarity Rarity => RelicRarity.Rare;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
		HoverTipFactory.FromPower<YachiyoMelodyPower>(),
	];

	public override string PackedIconPath => YachiyoRelicIcons.Icon;
	protected override string PackedIconOutlinePath => YachiyoRelicIcons.Outline;
	protected override string BigIconPath => YachiyoRelicIcons.Big;

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);

		if (Owner == null || player != Owner || Owner.Creature == null)
			return;

		Creature self = Owner.Creature;
		decimal melody = YachiyoMelodyPower.GetTotal(self);
		decimal collaboration = self.GetPowerAmount<YachiyoCollaborationPower>();

		// 两者都够 8 层就不触发
		if (melody >= MinimumLayers && collaboration >= MinimumLayers)
			return;

		if (melody < MinimumLayers)
			await YachiyoMelodyPower.AddRaw(choiceContext, self, MinimumLayers - melody, self, null);

		if (collaboration < MinimumLayers)
			await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, self,
				MinimumLayers - collaboration, self, null);

		Flash();
	}
}
