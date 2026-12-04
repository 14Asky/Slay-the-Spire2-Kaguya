using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Yachiyo.Powers;

/// 和声：累计打出 3 张牌获得 1 层旋律（3/6/9… 各触发一次）。
/// 计数口径整体对齐官方 OrbitPower：
/// - **InstanceType.Instanced**：每层独立实例、各自计数（打 2 次 = 两个独立进度条）
/// - **跨回合累计**，不按回合重置
/// - **counter / triggerCount 双字段**，一次跨多阈值时一次性补齐
/// 与官方的差别：官方 Orbit 是「每消耗 4 能量」，这里是「每打出 3 张牌」。
public sealed class YachiyoHarmonyPower : YachiyoPower
{
	private const int CardsPerTrigger = 3;

	private sealed class Data
	{
		public int cardsPlayed;
		public int triggerCount;
	}

	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	/// <summary>每层独立实例（参考 OrbitPower）—— 多层时各自维护进度。</summary>
	public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

	/// <summary>显示「还差几张牌触发」（每层各自显示）。</summary>
	public override int DisplayAmount => CardsPerTrigger - GetInternalData<Data>().cardsPlayed % CardsPerTrigger;

	protected override object InitInternalData() => new Data();

	public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayed(choiceContext, cardPlay);

		Creature? self = Owner;
		if (self?.Player == null || cardPlay.Player != self.Player)
			return;

		Data data = GetInternalData<Data>();
		data.cardsPlayed++;

		// 关键：通知 UI 重算 DisplayAmount，否则图标上的倒计时不会变
		InvokeDisplayAmountChanged();

		// 一次性补齐跨过的所有阈值（例如一次打出算多张时）
		int triggers = data.cardsPlayed / CardsPerTrigger - data.triggerCount;
		if (triggers <= 0)
			return;

		data.triggerCount += triggers;
		await YachiyoMelodyPower.Gain(choiceContext, self, triggers, self, null);
	}
}
