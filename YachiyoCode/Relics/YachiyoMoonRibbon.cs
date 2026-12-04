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

/// 月白丝带（普通）：回合开始时，歌姬形态下获得 1 层旋律，作战形态下获得 1 层协作。
public sealed class YachiyoMoonRibbon : YachiyoRelics
{
	public override RelicRarity Rarity => RelicRarity.Common;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoMelodyPower>(),
		HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
		HoverTipFactory.FromPower<YachiyoFormPower>(),
	];

	public override string PackedIconPath => YachiyoRelicIcons.Icon;
	protected override string PackedIconOutlinePath => YachiyoRelicIcons.Outline;
	protected override string BigIconPath => YachiyoRelicIcons.Big;

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);

		Creature? self = Owner?.Creature;
		if (self == null || player != Owner)
			return;

		switch (YachiyoFormPower.GetForm(self))
		{
			case YachiyoFormPower.Form.Song:
				await YachiyoMelodyPower.Gain(choiceContext, self, 1m, self, null);
				break;
			case YachiyoFormPower.Form.Battle:
				await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, self, 1m, self, null);
				break;
		}
	}
}
