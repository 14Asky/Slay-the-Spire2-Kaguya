using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Yachiyo.Character;
using Yachiyo.Extensions;

namespace Yachiyo.Relics;

/// 月见八千代遗物基类：统一遗物池归属与图标路径
[Pool(typeof(YachiyoRelicPool))]
public abstract class YachiyoRelics : CustomRelicModel
{
    public override string PackedIconPath
        => ($"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath().Length > 0
            && Godot.ResourceLoader.Exists($"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath()))
            ? $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath()
            : "yachiyo-powers.png".PowerImagePath();

    /// <summary>选中时的发光轮廓图。缺图时回退到主图，避免 "No loader found for resource" 刷屏。</summary>
    protected override string PackedIconOutlinePath
    {
        get
        {
            string outline = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();
            return Godot.ResourceLoader.Exists(outline) ? outline : PackedIconPath;
        }
    }

    protected override string BigIconPath
        => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}
