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

/// 守候（罕见 · 1 费 · 技能）：获得{Block:diff()}点格挡。每当你进入形态时，此牌获得的格挡增加{GrowStep:diff()}。
/// 升级：基础格挡 8；成长 4 → 5。
public sealed class YachiyoWatch() : YachiyoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	/// <summary>【记忆】：打出后生成残响复制。</summary>
	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[] { HoverTipFactory.FromPower<YachiyoFormPower>() };
	}

	private const string GrowStepKey = "GrowStep";

	/// <summary>基础 8 格挡（升级 10）；每次进入形态时 Block 数值本身 += 成长步长，卡面随之实时变化。</summary>
	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(8, ValueProp.Move),
		new DynamicVar(GrowStepKey, 4m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		decimal block = DynamicVars.Block.BaseValue;
		await CreatureCmd.GainBlock(Owner.Creature, block, ValueProp.Move, cardPlay);
	}

	/// <summary>累计的形态成长量（官方 Claw 的 ExtraDamageFromClawPlays 同款）。</summary>
	/// <summary>⚠ 联机注意：这是卡牌实例上的本地状态。引擎会同步卡牌本体，但若某端漏同步，
	/// 这里可能产生分歧；只影响显示/执行流程，不参与伤害结算。</summary>
	private decimal _extraBlockFromForms;

	private decimal ExtraBlockFromForms
	{
		get => _extraBlockFromForms;
		set
		{
			AssertMutable();
			_extraBlockFromForms = value;
		}
	}

	/// <summary>形态切换时由 YachiyoFormPower.SetForm 调用（遍历 PlayerCombatState.AllCards）。</summary>
	public void Grow()
	{
		decimal step = DynamicVars[GrowStepKey].BaseValue;
		DynamicVars.Block.BaseValue += step;
		ExtraBlockFromForms += step;
	}

	/// <summary>被降级时把成长量补回去（否则卡面会掉回 8）。</summary>
	protected override void AfterDowngraded()
	{
		base.AfterDowngraded();
		DynamicVars.Block.BaseValue += ExtraBlockFromForms;
	}

	/// <summary>升级：成长步长 +1（4 → 5）。</summary>
	protected override void OnUpgrade()
	{
		DynamicVars[GrowStepKey].UpgradeValueBy(1m);
	}
}
