using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

using MegaCrit.Sts2.Core.Models.CardPools;
namespace Yachiyo.Cards.Token;

[Pool(typeof(TokenCardPool))]
/// 伞切（衍生 · 1 费 · 攻击）：造成{Damage:diff()}点伤害2次，进入作战形态。
/// 升级：伤害 +1（3 → 4）。
public sealed class YachiyoUmbrellaSlash() : YachiyoCard(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
	/// <summary>固定 2 段。</summary>
	private const int Hits = 2;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoBattleFormPower>()
		};
	}

	protected override FormTip ShowFormTips => FormTip.Battle;

	public override List<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(3, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		for (int i = 0; i < Hits; i++)
		{
			if (cardPlay.Target is not { IsAlive: true })
				break;

			await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);
		}

		await YachiyoFormPower.SetForm(choiceContext, Owner.Creature, YachiyoFormPower.Form.Battle, this);
	}

	/// <summary>升级：每段伤害 3 → 4。</summary>
	protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1m);
}
