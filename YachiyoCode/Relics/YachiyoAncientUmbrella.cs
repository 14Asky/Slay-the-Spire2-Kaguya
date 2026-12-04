using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Yachiyo.Powers;

namespace Yachiyo.Relics;

/// 月见八千代的伞（先古遗物）：
/// 战斗开始时获得 5 层旋律；
/// 每回合第一次累计获得 3 层旋律时，抽 1 张牌。
public sealed class YachiyoAncientUmbrella : YachiyoRelics
{
	/// <summary>每回合累计获得多少层旋律时抽牌。</summary>
	public const decimal MelodyForDraw = 3m;

	/// <summary>触发时抽几张。</summary>
	public const int DrawCount = 1;

	/// <summary>本回合已累计获得的旋律。</summary>
	private decimal _melodyThisTurn;

	/// <summary>本回合是否已经因本遗物抽过牌。</summary>
	private bool _drawnThisTurn;

	/// <summary>战斗开始前获得的旋律（战斗开始的 5 层）不计入每回合累计。</summary>
	private bool _active;

	public override RelicRarity Rarity => RelicRarity.Ancient;

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<YachiyoMelodyPower>(),
		HoverTipFactory.FromPower<YachiyoFormPower>(),
	];

	public override async Task BeforeCombatStart()
	{
		await base.BeforeCombatStart();

		_melodyThisTurn = 0m;
		_drawnThisTurn = false;
		_active = false;

		if (Owner == null)
			return;

		var ctx = new ThrowingPlayerChoiceContext();
		Creature self = Owner.Creature;

		await PowerCmd.Apply<YachiyoFormPower>(ctx, self, (decimal)(int)YachiyoFormPower.Form.Daily, self, null);

		// 跨形态的「每回合第一次进入」标记需要一个常驻载体，缺了它歌姬首进补音符舞永远不会触发
		await PowerCmd.Apply<YachiyoFormCyclePower>(ctx, self, 1m, self, null);
		await YachiyoMelodyPower.Gain(ctx, self, 5m, self, null);

		Flash();
	}

	/// <summary>每回合开始时重置累计；从这一刻起才统计旋律。</summary>
	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		await base.AfterPlayerTurnStart(choiceContext, player);

		if (Owner == null || player != Owner)
			return;

		_melodyThisTurn = 0m;
		_drawnThisTurn = false;
		_active = true;
	}

	/// <summary>
	/// 旋律实际到手后由 <see cref="YachiyoMelodyPower"/> 调用：
	/// 本回合累计满 3 层时抽 1 张牌（每回合仅一次）。
	/// </summary>
	public static async Task NotifyMelodyGained(PlayerChoiceContext ctx, Creature? creature, decimal amount)
	{
		Player? player = creature?.Player;
		if (player == null || amount <= 0m)
			return;

		if (player.Relics.FirstOrDefault(r => r is YachiyoAncientUmbrella) is not YachiyoAncientUmbrella relic)
			return;

		await relic.OnMelodyGained(ctx, player, amount);
	}

	private async Task OnMelodyGained(PlayerChoiceContext ctx, Player player, decimal amount)
	{
		if (!_active || _drawnThisTurn)
			return;

		_melodyThisTurn += amount;
		if (_melodyThisTurn < MelodyForDraw)
			return;

		_drawnThisTurn = true;
		await CardPileCmd.Draw(ctx, DrawCount, player);
	}
}
