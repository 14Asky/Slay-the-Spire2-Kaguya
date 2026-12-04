using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Yachiyo;

/// <summary>
/// 八千代专属卡牌关键词。
/// <para>
/// [CustomEnum] 让 BaseLib 在 ModelDb.Init 时写入一个唯一的 CardKeyword 值；
/// [KeywordProperties(AutoKeywordPosition.After)] 让它在卡面描述末尾自动追加标题行。
/// </para>
/// <para>本地化键 = 命名空间首段大写 + '-' + 字段名大写，即 YACHIYO-MEMORY / YACHIYO-ECHO。</para>
/// </summary>
public static class YachiyoKeywords
{
	/// <summary>记忆：打出后本牌消耗，并把一张削弱版复制（虚无 + 消耗）放入抽牌堆底部。</summary>
	[CustomEnum(null)]
	[KeywordProperties(AutoKeywordPosition.After)]
	public static CardKeyword Memory;

	/// <summary>
	/// 残响：由「记忆」生成的复制体。
	/// 只出现在复制上，用于让卡牌能识别 / 检索「这是记忆牌的复制」，而不是靠 IsClone 推断。
	/// </summary>
	[CustomEnum(null)]
	[KeywordProperties(AutoKeywordPosition.After)]
	public static CardKeyword Echo;
}
