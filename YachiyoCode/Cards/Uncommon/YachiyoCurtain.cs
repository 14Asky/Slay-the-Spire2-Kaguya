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

/// 感激不尽（罕见 · 1 费 · 技能）：获得{Block:diff()}点格挡，退出当前形态，
/// 并将所有协作转化为等层数的旋律（升级后为等层数 +1）。
public sealed class YachiyoCurtain() : YachiyoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoFormPower>(),
			HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
			HoverTipFactory.FromPower<YachiyoMelodyPower>()
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<YachiyoMelodyPower>(2m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		// ① 获得 2 层旋律
		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);

		// ② 退出当前形态（回到日常）
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Daily, this);

		// 协作 → 等层数旋律（升级后 +1）
		decimal collab = Owner.Creature.GetPowerAmount<YachiyoCollaborationPower>();
		if (collab <= 0m)
			return;

		if (Owner.Creature.GetPower<YachiyoCollaborationPower>() is { } power)
			await PowerCmd.ModifyAmount(choiceContext, power, -collab, Owner.Creature, this);

		decimal melody = collab + (IsUpgraded ? 1m : 0m);
		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature, melody, Owner.Creature, this);
	}


	/// <summary>升级：费用 1 → 0（旋律固定 2 层；协作转旋律仍享 +1）。</summary>
	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
