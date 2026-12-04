using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Yachiyo.Powers;

/// 歌姬形态（独立 buff）：进入时给 2 层旋律、每回合第一次进入补一张音符舞。
public sealed class YachiyoSongFormPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Single;

	public override int DisplayAmount => 0;

	/// <summary>进入歌姬形态时的结算（由 YachiyoFormPower.SetForm 调用）。</summary>
	public static async Task OnEnter(PlayerChoiceContext ctx, Creature creature)
	{
		// 积蓄 → 等层数旋律（不走 Gain，避免被形态加成）
		await YachiyoSavingsPower.ConvertToMelody(ctx, creature);
		// 「每次进入歌姬形态时，获得 1 层旋律」+「此形态下每次获得旋律额外 +1 层」
		// → 走 Gain，合计 2 层（这是设计意图，不是 bug）
		await YachiyoMelodyPower.Gain(ctx, creature, 1m, creature, null);

		YachiyoFormCyclePower? cycle = YachiyoFormCyclePower.Get(creature);
		if (cycle == null || cycle.SongEnteredThisTurn)
			return;

		cycle.SongEnteredThisTurn = true;

		Player? player = creature.Player;
		PlayerCombatState? pcs = player?.PlayerCombatState;
		if (pcs == null || creature.CombatState == null)
			return;

		if (pcs.Hand.Cards.Any(c => c is Cards.Token.YachiyoNoteDance))
			return;

		CardModel? dance = creature.CombatState.CreateCard<Cards.Token.YachiyoNoteDance>(player);
		if (dance == null)
			return;

		// 勤加练习：生成的音符舞一律升级版
		if (creature.GetPower<YachiyoPracticePower>() != null)
			CardCmd.Upgrade(dance);

		await CardPileCmd.AddGeneratedCardToCombat(dance, PileType.Hand, player, CardPilePosition.Top);
	}
}
