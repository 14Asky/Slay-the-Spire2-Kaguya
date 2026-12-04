using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Yachiyo.Powers;

namespace Yachiyo.Cards.Uncommon;

/// 舞步（罕见 · 1 费 · 攻击）：造成{Damage:diff()}点伤害，获得{YachiyoMelodyPower:diff()}层旋律。歌姬形态下，消耗手牌中的1张音符舞，
/// 使本牌获得重放1。
/// 打出后置于抽牌堆顶部。升级：伤害 6 → 8；旋律 1 → 2。
public sealed class YachiyoPoise() : YachiyoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
	protected override FormTip ShowFormTips => FormTip.Song;

	protected override IEnumerable<IHoverTip> GetCustomHoverTips()
	{
		return new IHoverTip[]
		{
			HoverTipFactory.FromPower<YachiyoSongFormPower>(),
			HoverTipFactory.FromPower<YachiyoMelodyPower>(),
			HoverTipFactory.FromCard<Token.YachiyoNoteDance>(),
			// 官方「重构」同款：解释「重放」词条的静态提示
			HoverTipFactory.Static(StaticHoverTip.ReplayStatic)
		};
	}

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(6, ValueProp.Move),
		new PowerVar<YachiyoMelodyPower>(1m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

		await YachiyoMelodyPower.Gain(choiceContext, Owner.Creature,
			DynamicVars[nameof(YachiyoMelodyPower)].BaseValue, Owner.Creature, this);

		// 歌姬形态且手牌有音符舞：消耗它，本牌重放 1
		if (!CanReplayInSong)
			return;

		CardModel? dance = PileType.Hand.GetPile(Owner).Cards
			.FirstOrDefault(c => c is Token.YachiyoNoteDance);

		if (dance == null)
			return;

		await CardCmd.Exhaust(choiceContext, dance);
		BaseReplayCount += 1;
	}

	/// <summary>歌姬形态下打出后，把本牌置于抽牌堆顶部（而不是进弃牌堆）。其它形态正常进弃牌堆。</summary>
	public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await base.AfterCardPlayedLate(choiceContext, cardPlay);

		if (!ReferenceEquals(cardPlay.Card, this) || Owner?.Creature == null)
			return;

		if (CurrentForm != YachiyoFormPower.Form.Song)
			return;

		await CardPileCmd.Add(this, PileType.Draw, CardPilePosition.Top, null, false);
	}

	/// <summary>歌姬形态且手牌里有音符舞时，本牌才能消耗它获得重放 1。</summary>
	private bool CanReplayInSong
	{
		get
		{
			if (Owner?.Creature == null || CurrentForm != YachiyoFormPower.Form.Song)
				return false;
			return PileType.Hand.GetPile(Owner).Cards.Any(c => c is Token.YachiyoNoteDance);
		}
	}

	/// <summary>金光 = 加成是否真的生效（对齐官方 PactsEnd 的写法）。</summary>
	protected override bool ShouldGlowGoldInternal => CanReplayInSong;

	/// <summary>升级：伤害 6 → 8，旋律 1 → 2。</summary>
	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(2m);
		DynamicVars[nameof(YachiyoMelodyPower)].UpgradeValueBy(1m);
	}
}
