using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Common;

/// 指点（普通 · 1 费 · 技能）：给予{VulnerablePower:diff()}层易伤。抽取1张攻击牌。
/// 升级：费用 -1。
public sealed class YachiyoGuide() : YachiyoCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<VulnerablePower>(),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Memory),
			HoverTipFactory.FromKeyword(YachiyoKeywords.Echo)
		};
	}

	public override List<CardKeyword> CanonicalKeywords => [YachiyoKeywords.Memory];

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VulnerablePower>(2m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (cardPlay.Target is { IsAlive: true } target)
			await PowerCmd.Apply<VulnerablePower>(choiceContext, target,
				DynamicVars[nameof(VulnerablePower)].BaseValue, Owner.Creature, this);

		await YachiyoFormPower.DrawAttackCard(choiceContext, Owner.Creature);
	}

	protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
