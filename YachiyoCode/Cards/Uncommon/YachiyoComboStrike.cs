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

/// 连击（罕见 · 1 费 · 攻击）：造成{Damage:diff()}点伤害。作战形态下，打出时将此牌变化为高速连击。
/// 升级：伤害 +3。
public sealed class YachiyoComboStrike() : YachiyoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBattleFormPower>(),
			HoverTipFactory.FromCard<Token.YachiyoRapidCombo>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

		if (!CanTransformInBattle)
			return;

		if (CombatState?.CreateCard<Token.YachiyoRapidCombo>(Owner) is not { } rapid)
			return;

		// 升级版：CreateCard 出来的是未入场实例（AssertMutable 通过），可以直接升级
		if (IsUpgraded)
			CardCmd.Upgrade(rapid);

		// 官方「变化」机制（对齐 MourningBlow）：引擎在打牌流程末尾把本牌替换成 rapid，
		// 本牌既不进弃牌堆也不进消耗堆。
		TransformIntoAfterPlay = rapid;
	}

	/// <summary>作战形态下打出后会变化为「高速连击」。</summary>
	private bool CanTransformInBattle
		=> Owner?.Creature != null && CurrentForm == YachiyoFormPower.Form.Battle;

	/// <summary>金光 = 变化是否真的生效（对齐官方 PactsEnd 的写法）。</summary>
	protected override bool ShouldGlowGoldInternal => CanTransformInBattle;


	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
