using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 绽放（罕见 · 1 费 · 攻击）：进入歌姬形态，对所有敌人造成你当前旋律层数{Multiplier:diff()}倍的伤害。
/// 升级：倍率 +1。
public sealed class YachiyoGrandShow() : YachiyoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
	private const string MultiplierKey = "Multiplier";

	/// <summary>旋律层数 → 伤害倍率：基础 2 倍，升级 3 倍。</summary>
	protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(MultiplierKey, 3m)];

	protected override FormTip ShowFormTips => FormTip.Song;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromPower<YachiyoSongFormPower>()
		};
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// 进入歌姬形态（触发形态的「进入奖励 +1 层、额外 +1 层」等既有规则）
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Song, this);

		// 按当前旋律层数 × 倍率，对所有敌人造成伤害
		decimal melody = YachiyoMelodyPower.GetTotal(Owner.Creature);
		ICombatState? combatState = CombatState ?? Owner.Creature.CombatState;
		if (melody <= 0m || combatState == null)
			return;

		await DamageCmd.Attack(melody * DynamicVars[MultiplierKey].BaseValue)
			.FromCard(this, cardPlay)
			.TargetingAllOpponents(combatState)
			.Execute(choiceContext);
	}


	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
