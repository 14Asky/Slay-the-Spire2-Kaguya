using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Yachiyo.Powers;

/// 休止：每当你累计获得「阈值」层旋律，获得「层数」层协作。
/// 阈值由卡面决定（4，升级 3）；层数 = 打出过几张休止（1 张 → 1 协作，2 张 → 2 协作）。
public sealed class YachiyoRestPower : YachiyoPower
{
	/// <summary>累计已获得但尚未凑满一轮的旋律。</summary>
	private decimal _accum;

	/// <summary>打出过几张休止（= 每次触发给的协作层数）。</summary>
	private decimal _layers;

	/// <summary>触发阈值（旋律层数）。</summary>
	private decimal _threshold = 4m;

	public override PowerType Type => PowerType.Buff;

	/// <summary>不叠加 Amount，层数用私有字段维护，避免把阈值和层数混在一起。</summary>
	public override PowerStackType StackType => PowerStackType.None;

	public override int DisplayAmount => (int)_layers;

	/// <summary>由卡牌 OnPlay 调用：设置阈值并叠加一层。</summary>
	public void Configure(decimal threshold)
	{
		AssertMutable();
		_threshold = threshold > 0m ? threshold : 1m;
		_layers += 1m;
		InvokeDisplayAmountChanged();
	}

	/// <summary>由 YachiyoMelodyPower.Gain 在获得旋律后调用。</summary>
	public async Task OnMelodyGained(PlayerChoiceContext ctx, Creature creature, decimal layers)
	{
		if (creature == null || layers <= 0m || _layers <= 0m || _threshold <= 0m)
			return;

		_accum += layers;

		int procs = 0;
		while (_accum >= _threshold)
		{
			_accum -= _threshold;
			procs++;
		}

		if (procs <= 0)
			return;

		Flash();
		await PowerCmd.Apply<YachiyoCollaborationPower>(ctx, creature, _layers * procs, creature, null);
	}
}
