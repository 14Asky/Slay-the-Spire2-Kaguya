using Godot;
using MegaCrit.Sts2.Core.Nodes.RestSite;

/// <summary>八千代的休息场景角色节点（场景由 CustomRestSiteAnimPath 注册）。
/// 必须放在全局命名空间 —— Godot 的 C# 脚本绑定按「文件路径 → 类名」查找，
/// 带 namespace 时引擎会报 "associated class could not be found"。</summary>
public partial class YachiyoRestSite : NRestSiteCharacter
{
}
