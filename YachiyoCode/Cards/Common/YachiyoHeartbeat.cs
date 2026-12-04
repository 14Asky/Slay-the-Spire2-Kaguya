using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 欢迎仪式（普通 · 1 费 · 攻击）：对所有敌人造成{Damage:diff()}点伤害。歌姬形态下，每命中1个目标获得1层旋律。
/// 升级：伤害 +3。
public sealed class YachiyoHeartbeat() : YachiyoCard(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoSongFormPower>(),
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Song;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (Owner.Creature.CombatState is not { } combatState)
			return;

		List<Creature> enemies = combatState.HittableEnemies.Where(e => e.IsAlive).ToList();
		if (enemies.Count == 0)
			return;

		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.TargetingAllOpponents(combatState)
			.Execute(choiceContext);

		if (CanGainMelodyInSong)
			await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
				enemies.Count, Owner.Creature, this);
	}

	/// <summary>歌姬形态下每命中一个目标获得 1 层旋律。</summary>
	private bool CanGainMelodyInSong
		=> Owner?.Creature != null && CurrentForm == YachiyoFormPower.Form.Song;

	/// <summary>金光 = 加成是否真的生效（对齐官方 PactsEnd 的写法）。</summary>
	protected override bool ShouldGlowGoldInternal => CanGainMelodyInSong;

	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
	/// <summary>悬停提示：形态与旋律。</summary>
}
