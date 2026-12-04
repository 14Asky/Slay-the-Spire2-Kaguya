using Godot;

namespace Yachiyo.Extensions;

/// mod 资源路径
public static class PathExtensions
{
    public const string Root = "res://Yachiyo";

    public static string ImagePath(this string name) => $"{Root}/images/{name}";

    public static string CardImagePath(this string name) => $"{Root}/images/cards/{name}";

    public static string BigCardImagePath(this string name) => $"{Root}/images/cards/big/{name}";

    public static string PowerImagePath(this string name) => $"{Root}/images/powers/{name}";

    public static string OrbImagePath(this string name) => $"{Root}/images/orbs/{name}";

    /// <summary>宝珠的 Godot 场景（视觉模型），放在 mod 的 scenes/orbs/orb_visuals/ 下。</summary>
    public static string OrbScenePath(this string name) => $"{Root}/scenes/orbs/orb_visuals/{name}";

    public static string RelicImagePath(this string name) => $"{Root}/images/relics/{name}";

    public static string PotionImagePath(this string name) => $"{Root}/images/potions/{name}";

    public static string BigPotionImagePath(this string name) => $"{Root}/images/potions/big/{name}";

    public static string BigRelicImagePath(this string name) => $"{Root}/images/relics/big/{name}";

    public static string CharacterUiPath(this string name) => $"{Root}/images/charui/{name}";

    /// <summary>卡框贴图（scenes/cards/）。</summary>
    public static string CardFramePath(this string name) => $"{Root}/scenes/cards/{name}";

/// 资源不存在时返回 null，交给游戏走原生回落逻辑
    public static string ExistsOrNull(this string path) => ResourceLoader.Exists(path) ? path : null;
}
