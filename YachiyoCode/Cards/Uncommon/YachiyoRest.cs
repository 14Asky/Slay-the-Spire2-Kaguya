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

namespace Yachiyo.Cards.Uncommon;

/// 休止（罕见 · 1 费 · 攻击）：造成{Damage:diff()}点伤害，退出当前形态，进入歌姬形态。
/// 升级：伤害 9 → 12。
public sealed class YachiyoRest() : YachiyoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoSongFormPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Song;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, ValueProp.Move)];

	/// <summary>
	/// 造成伤害后「重新进入」歌姬形态：先退出到日常形态，再进入歌姬。
	///
	/// 为什么必须分两步：<see cref="YachiyoFormPower.SetForm"/> 开头有
	/// <c>if (GetForm(creature) == form) return;</c> —— 已在歌姬形态时直接返回，
	/// 不会触发进入奖励（音符舞）。先切到日常再切回歌姬，才能拿到音符舞。
	///
	/// 这是有意为之的「两次形态进入」：引导、守候等「进入形态」奖励会各触发两次，
	/// 与「迎接」的退出写法保持同一套语义。
	/// </summary>
	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

		// ① 退出当前形态（已在日常时无副作用）
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Daily, this);

		// ② 重新进入歌姬形态 → 正常触发进入奖励（音符舞）
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Song, this);
	}


	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);   // 9 → 12
}
