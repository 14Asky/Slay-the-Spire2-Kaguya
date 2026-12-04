using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Yachiyo.Powers;

/// 积蓄：日常形态下累积；进入歌姬形态时转为等层数旋律，进入作战形态时转为等层数协作。
/// 进作战时在「旋律 → 协作」结算之后再转化（见 YachiyoFormPower.EnterBattle）。
public sealed class YachiyoSavingsPower : YachiyoPower
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override int DisplayAmount => (int)Amount;

	public static decimal GetAmount(Creature creature)
		=> creature?.GetPowerAmount<YachiyoSavingsPower>() ?? 0m;

	public static async Task Gain(PlayerChoiceContext ctx, Creature creature, decimal amount)
	{
		if (creature == null || amount <= 0m)
			return;

		await PowerCmd.Apply<YachiyoSavingsPower>(ctx, creature, amount, creature, null);
	}

	/// <summary>清空积蓄并返回层数（不足 1 层返回 0 且不清空）。</summary>
	private static async Task<decimal> Drain(PlayerChoiceContext ctx, Creature creature)
	{
		YachiyoSavingsPower? power = creature?.GetPower<YachiyoSavingsPower>();
		if (power == null || power.Amount <= 0m)
			return 0m;

		decimal amount = power.Amount;
		await PowerCmd.ModifyAmount(ctx, power, -amount, creature, null);
		return amount;
	}

	/// <summary>进歌姬形态：转为等层数<b>旋律</b>（走 AddRaw，不吃歌姬的额外 +1）。</summary>
	public static async Task ConvertToMelody(PlayerChoiceContext ctx, Creature creature)
	{
		if (creature == null)
			return;

		decimal amount = await Drain(ctx, creature);
		if (amount <= 0m)
			return;

		await YachiyoMelodyPower.AddRaw(ctx, creature, amount, creature, null);
	}

	/// <summary>进作战形态：转为等层数<b>协作</b>（直接加，不会再被「旋律→协作」二次换算）。</summary>
	public static async Task ConvertToCollaboration(PlayerChoiceContext ctx, Creature creature)
	{
		if (creature == null)
			return;

		decimal amount = await Drain(ctx, creature);
		if (amount <= 0m)
			return;

		await PowerCmd.Apply<YachiyoCollaborationPower>(ctx, creature, amount, creature, null);
	}
}
