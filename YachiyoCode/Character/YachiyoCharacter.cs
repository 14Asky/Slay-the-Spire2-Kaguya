using System.Collections.Generic;
using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.PotionPools;
using MegaCrit.Sts2.Core.Models.RelicPools;
using Yachiyo.Cards.Basic;
using Yachiyo.Cards.Common;
using Yachiyo.Extensions;
using Yachiyo.Relics;

namespace Yachiyo.Character;

/// 月见八千代 · 电子歌姬
public class YachiyoCharacter : PlaceholderCharacterModel
{
    /// <summary>角色唯一 ID（同时用作卡池 Title / 遗物池 EnergyColorName）。</summary>
    public const string CharacterId = "Yachiyo";

    /// <summary>占位符资源：借用游戏内已有的角色美术作为占位（图标 / 音效 / 能量槽等）。</summary>
    public override string PlaceholderID => "silent";

    /// <summary>
    /// 休息场景：必须显式覆写。
    /// 基类 PlaceholderCharacterModel 会拼成 rest_site/characters/{PlaceholderID}_rest_site，
    /// 而本角色 PlaceholderID 是 "silent"，直接拼会去加载猎手的休息场景。
    /// </summary>
    public override string? CustomRestSiteAnimPath
        => "res://Yachiyo/scenes/rest_site/characters/yachiyo_rest_site.tscn";

    /// <summary>商店场景：使用八千代自己的立绘（撑红伞的待机图）。</summary>
    public override string? CustomMerchantAnimPath
        => "res://Yachiyo/scenes/merchant/characters/yachiyo_merchant.tscn";


/// 战斗立绘：静态待机图（AnimatedSprite2D 单帧 Idle）
    public override string CustomVisualPath => "res://Yachiyo/scenes/creature_visuals/YachiyoVisual.tscn";

    /// <summary>角色主题色。</summary>
    public static readonly Color Color = new Color("#8a7fd6");

    public override Color NameColor => Color;

    public override CharacterGender Gender => CharacterGender.Feminine;

    /// <summary>初始生命值。</summary>
    public override int StartingHp => 75;

    /// <summary>初始卡组：4 打击 + 4 防御 + 1 变装 + 1 律动（共 10 张）。</summary>
    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<YachiyoStrike>(),
        ModelDb.Card<YachiyoStrike>(),
        ModelDb.Card<YachiyoStrike>(),
        ModelDb.Card<YachiyoStrike>(),
        ModelDb.Card<YachiyoDefend>(),
        ModelDb.Card<YachiyoDefend>(),
        ModelDb.Card<YachiyoDefend>(),
        ModelDb.Card<YachiyoDefend>(),
        ModelDb.Card<YachiyoCostumeChange>(),
        ModelDb.Card<YachiyoRhythm>(),
    ];

    /// <summary>初始遗物：月见伞。</summary>
    public override IReadOnlyList<RelicModel> StartingRelics => [ModelDb.Relic<YachiyoIdolRelic>()];

    public override CardPoolModel CardPool => ModelDb.CardPool<YachiyoCardPool>();

    public override RelicPoolModel RelicPool => ModelDb.RelicPool<YachiyoRelicPool>();

    public override PotionPoolModel PotionPool => ModelDb.PotionPool<YachiyoPotionPool>();

    // ------------------------------------------------------------------
    // UI 资源：素材未就位时返回 null，走游戏原生回落。
    // ------------------------------------------------------------------
    public override string CustomIconTexturePath => "character_icon_yachiyo.png".CharacterUiPath().ExistsOrNull();

    /// <summary>
    /// 顶栏头像场景（与辉夜 character_icon_char_name.tscn 同结构：铺满的 TextureRect）。
    /// 只给贴图路径不够 —— 官方 Icon 是「场景」不是「贴图」，缺这个属性会用官方内置的占位头像。
    /// </summary>
    public override string CustomIconPath => "res://Yachiyo/scenes/character_icons/character_icon_yachiyo.tscn".ExistsOrNull();

    public override string CustomCharacterSelectIconPath => "char_select_yachiyo.png".CharacterUiPath().ExistsOrNull();

    public override string CustomCharacterSelectLockedIconPath => "char_select_yachiyo_locked.png".CharacterUiPath().ExistsOrNull();

    public override string CustomMapMarkerPath => "map_marker_yachiyo.png".CharacterUiPath().ExistsOrNull();

    /// 自定义战斗能量球（5 层叠加）。BaseLib 会把普通 Godot 场景转成 NEnergyCounter。
    public override string? CustomEnergyCounterPath => "res://Yachiyo/scenes/combat/yachiyo_energy_counter.tscn";

    /// <summary>选人背景大图（char_yachiyo_bg.png，3840×2160，由 char_select_bg.tscn 承载）。</summary>
    public override string CustomCharacterSelectBg => "res://Yachiyo/scenes/char_select/char_select_bg.tscn";

    // ── 手部模型（联机时的「剪刀石头布」对抗手势）──
    // 借用辉夜的素材，但文件名改成 yachiyo_* 以免和辉夜 mod 的贴图冲突。
    public override string? CustomArmPointingTexturePath
        => "res://Yachiyo/scenes/hands/multiplayer_hand_yachiyo_point.png";

    public override string? CustomArmRockTexturePath
        => "res://Yachiyo/scenes/hands/multiplayer_hand_yachiyo_rock.png";

    public override string? CustomArmPaperTexturePath
        => "res://Yachiyo/scenes/hands/multiplayer_hand_yachiyo_paper.png";

    public override string? CustomArmScissorsTexturePath
        => "res://Yachiyo/scenes/hands/multiplayer_hand_yachiyo_scissors.png";

    public override Color EnergyLabelOutlineColor => Colors.Black;

    public override Color MapDrawingColor => Color;

    public override Color RemoteTargetingLineColor => Color;

    public override Color RemoteTargetingLineOutline => Color;

    public override List<string> GetArchitectAttackVfx() =>
    [
        "vfx/vfx_attack_blunt",
        "vfx/vfx_attack_slash",
    ];
}
