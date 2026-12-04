using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using Yachiyo.Extensions;

namespace Yachiyo.Powers;

/// 八千代能力基类：每个能力优先用 images/powers/<ID>.png，缺图时回落到旧图集。
public abstract class YachiyoPower : CustomPowerModel
{
	private const string Sheet = "yachiyo-powers.png";

	private string IconPath
	{
		get
		{
			string path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
			return ResourceLoader.Exists(path) ? path : Sheet.PowerImagePath();
		}
	}

	public override string CustomPackedIconPath => IconPath;

	public override string CustomBigIconPath => IconPath;
}
