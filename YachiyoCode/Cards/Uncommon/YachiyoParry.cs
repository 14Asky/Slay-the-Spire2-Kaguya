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

/// 招架（罕见 · 1 费 · 技能）：进入{作战形态}，获得{Block:diff()}点格挡，
/// 本回合内你接下来的{ParryCount:diff()}张攻击牌打出时不消耗{协作}。
/// 升级：格挡 8 → 10，免消耗张数 1 → 2。
public sealed class YachiyoParry() : YachiyoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	private const string ParryKey = "ParryCount";

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBattleFormPower>(),
			HoverTipFactory.FromPower<YachiyoCollaborationPower>(),
			HoverTipFactory.FromPower<YachiyoParryPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Battle;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(8, ValueProp.Move),
		new DynamicVar(ParryKey, 1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Battle, this);

		await CommonActions.CardBlock(this, cardPlay);

		await PowerCmd.Apply<YachiyoParryPower>(choiceContext, Owner.Creature,
			DynamicVars[ParryKey].BaseValue, Owner.Creature, this);
	}

	/// <summary>升级：格挡 8 → 10，免消耗张数 1 → 2。</summary>
	protected override void OnUpgrade()
	{
		DynamicVars.Block.UpgradeValueBy(2m);
		DynamicVars[ParryKey].UpgradeValueBy(1m);
	}
}
