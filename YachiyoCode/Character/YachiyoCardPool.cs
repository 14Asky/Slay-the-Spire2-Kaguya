using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Cards.Ancient;
using Yachiyo.Cards.Basic;
using Yachiyo.Cards.Common;
using Yachiyo.Cards.Rare;
using Yachiyo.Cards.Uncommon;
using Yachiyo.Extensions;

namespace Yachiyo.Character;

/// <summary>月见八千代专属卡池。</summary>
public class YachiyoCardPool : CustomCardPoolModel
{
	public override string Title => YachiyoCharacter.CharacterId;

/// 卡框着色材质名
	public override string CardFrameMaterialPath => "yachiyo";

	public override Color ShaderColor => new Color("#8a7fd6");

	public override string BigEnergyIconPath => "big_energy.png".CharacterUiPath().ExistsOrNull();

	public override string TextEnergyIconPath => "text_energy.png".CharacterUiPath().ExistsOrNull();

	public override Color DeckEntryCardColor => new Color("#8a7fd6");

	public override bool IsColorless => false;

	/// <summary>卡框：借用辉夜的三张卡框（攻击 / 技能 / 能力）。</summary>
	public override Texture2D CustomFrame(CustomCardModel card)
	{
		string kind = card.Type switch
		{
			CardType.Attack => "attack",
			CardType.Power => "power",
			_ => "skill",
		};

		string path = $"card_frame_{kind}.png".CardFramePath();
		return ResourceLoader.Exists(path) ? ResourceLoader.Load<Texture2D>(path) : null;
	}

	protected override CardModel[] GenerateAllCards()
	{
		return
		[
			// ---- 基本牌（打击 / 防御 / 变装 / 律动；妆点/伞切为 token，不进卡池） ----
			ModelDb.Card<YachiyoStrike>(),
			ModelDb.Card<YachiyoDefend>(),
			ModelDb.Card<YachiyoCostumeChange>(),
			ModelDb.Card<YachiyoRhythm>(),

			// ---- 普通 ----
			ModelDb.Card<YachiyoConsolidate>(),
			ModelDb.Card<YachiyoHibernate>(),
			ModelDb.Card<YachiyoSing>(),
			ModelDb.Card<YachiyoRepair>(),
			ModelDb.Card<YachiyoWelcome>(),
			ModelDb.Card<YachiyoTurningPoint>(),
			ModelDb.Card<YachiyoFishSurge>(),
			ModelDb.Card<YachiyoBattlePrep>(),
			ModelDb.Card<YachiyoMemory>(),
			ModelDb.Card<YachiyoEnsemble>(),
			ModelDb.Card<YachiyoCombo>(),
			ModelDb.Card<YachiyoReturn>(),
			ModelDb.Card<YachiyoStrain>(),
			ModelDb.Card<YachiyoGuide>(),
			ModelDb.Card<YachiyoWorry>(),
			ModelDb.Card<YachiyoChase>(),
			ModelDb.Card<YachiyoHeartbeat>(),
			ModelDb.Card<YachiyoEcho>(),
			ModelDb.Card<YachiyoReminisce>(),
			ModelDb.Card<YachiyoPlaint>(),

			// ---- 罕见 ----
			ModelDb.Card<YachiyoParry>(),
			ModelDb.Card<YachiyoKoiSwim>(),
			ModelDb.Card<YachiyoStarSea>(),
			ModelDb.Card<YachiyoSprint>(),
			ModelDb.Card<YachiyoClearThroat>(),
			ModelDb.Card<YachiyoOpening>(),
			ModelDb.Card<YachiyoRest>(),
			ModelDb.Card<YachiyoFinale>(),
			ModelDb.Card<YachiyoSoloSing>(),
			ModelDb.Card<YachiyoTideSound>(),
			ModelDb.Card<YachiyoHarmony>(),
			ModelDb.Card<YachiyoPlay>(),
			ModelDb.Card<YachiyoScene>(),
			ModelDb.Card<YachiyoAwakening>(),
			ModelDb.Card<YachiyoPast>(),
			ModelDb.Card<YachiyoLikeSmoke>(),
			ModelDb.Card<YachiyoRummage>(),
			ModelDb.Card<YachiyoRecall>(),
			ModelDb.Card<YachiyoWarmup>(),
			ModelDb.Card<YachiyoFlail>(),
			ModelDb.Card<YachiyoSharedFate>(),
			ModelDb.Card<YachiyoShard>(),
			ModelDb.Card<YachiyoMemorySeek>(),
			ModelDb.Card<YachiyoPoise>(),
			ModelDb.Card<YachiyoPierce>(),
			ModelDb.Card<YachiyoChain>(),
			ModelDb.Card<YachiyoIndulge>(),
			ModelDb.Card<YachiyoGrandShow>(),
			ModelDb.Card<YachiyoGuidance>(),
			ModelDb.Card<YachiyoRubbing>(),
			ModelDb.Card<YachiyoAnnihilate>(),
			ModelDb.Card<YachiyoPracticeMore>(),
			ModelDb.Card<YachiyoAccent>(),
			ModelDb.Card<YachiyoBurnout>(),
			ModelDb.Card<YachiyoOldDebt>(),
			ModelDb.Card<YachiyoFarewell>(),
			ModelDb.Card<YachiyoBubble>(),
			ModelDb.Card<YachiyoWatch>(),
			ModelDb.Card<YachiyoLoneliness>(),
			ModelDb.Card<YachiyoPractice>(),
			ModelDb.Card<YachiyoEchoForm>(),
			ModelDb.Card<YachiyoUpstream>(),
			ModelDb.Card<YachiyoCurtain>(),
			ModelDb.Card<YachiyoFade>(),
			ModelDb.Card<YachiyoPrelude>(),
			ModelDb.Card<YachiyoComboStrike>(),
			ModelDb.Card<YachiyoGrandFinale>(),
			ModelDb.Card<YachiyoAllIn>(),
			ModelDb.Card<YachiyoDreamMelody>(),
			ModelDb.Card<YachiyoTsukuyomiField>(),
			ModelDb.Card<YachiyoRout>(),
			ModelDb.Card<YachiyoMoonMirror>(),
			ModelDb.Card<YachiyoDailyPrep>(),

			// ---- 多认联机（罕见） ----
			ModelDb.Card<YachiyoAssist>(),
			ModelDb.Card<YachiyoDuet>(),
			ModelDb.Card<YachiyoPointing>(),

			// ---- 稀有 ----
			ModelDb.Card<YachiyoStoryStart>(),
			ModelDb.Card<YachiyoGrandOpus>(),
			ModelDb.Card<YachiyoIllusion>(),
			ModelDb.Card<YachiyoUmbrellaDance>(),
			ModelDb.Card<YachiyoMarch>(),
			ModelDb.Card<YachiyoMemorySurge>(),
			ModelDb.Card<YachiyoSlugDance>(),

			// ---- 先古 ----
			ModelDb.Card<YachiyoOpeningDance>(),
			ModelDb.Card<YachiyoEightHundredGods>(),
			// ---- 多认联机（稀有） ----
			ModelDb.Card<YachiyoNewHope>(),
			ModelDb.Card<YachiyoSympathy>(),

		];
	}
}
