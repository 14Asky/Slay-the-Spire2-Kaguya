using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Yachiyo.Powers;

namespace Yachiyo.Relics;

/// 舞台灯（罕见）：每回合你打出的前 3 张技能牌，各获得 1 层协作。
public sealed class YachiyoStageLight : YachiyoRelics
{
	/// <summary>每回合计入的技能牌张数。</summary>
	public const int SkillsPerTurn = 3;

	/// <summary>本回合已经计入的技能牌张数。</summary>
	private int _skillsThisTurn;

	public override RelicRarity Rarity => RelicRarity.Uncommon;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
	];

	public override string PackedIconPath => YachiyoRelicIcons.Icon;
	protected override string PackedIconOutlinePath => YachiyoRelicIcons.Outline;
	protected override string BigIconPath => YachiyoRelicIcons.Big;

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);

		if (Owner == null || player != Owner)
			return;

		_skillsThisTurn = 0;
	}

	public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayed(choiceContext, cardPlay);

		Creature? self = Owner?.Creature;
		if (self == null || cardPlay.Player != Owner)
			return;

		if (cardPlay.Card.Type != CardType.Skill)
			return;

		// 只算系列中的第一次，避免重放叠加
		if (!cardPlay.IsFirstInSeries)
			return;

		if (_skillsThisTurn >= SkillsPerTurn)
			return;

		_skillsThisTurn++;
		await PowerCmd.Apply<YachiyoCollaborationPower>(choiceContext, self, 1m, self, null);
	}
}
