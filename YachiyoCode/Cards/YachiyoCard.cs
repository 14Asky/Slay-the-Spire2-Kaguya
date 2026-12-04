using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Yachiyo.Character;
using Yachiyo.Extensions;
using Yachiyo.Powers;

namespace Yachiyo.Cards;

/// 月见八千代卡牌基类：统一卡池归属、悬停提示、卡面图回落
[Pool(typeof(YachiyoCardPool))]
public abstract class YachiyoCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    /// <summary>
    /// 本牌打出后是否**不消耗协作**（攻击牌默认会把协作层数减半）。
    /// 覆写为 true 的牌：自身结算完全不吃掉协作，但协作提供的伤害加成照常生效。
    /// </summary>
    public virtual bool SkipsCollaborationSpend => false;

    /// <summary>悬停提示装配顺序：官方原生 → 子类自定义。</summary>
    protected sealed override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            foreach (IHoverTip tip in base.ExtraHoverTips)
                yield return tip;

            foreach (IHoverTip tip in GetCustomHoverTips())
                yield return tip;
        }
    }

    /// <summary>
    /// 悬停提示：按卡面实际涉及的机制自动装配。
    /// 记忆词条 / 旋律 / 协作 / 积蓄 由变量或关键词推导；子类可继续覆写追加。
    /// </summary>
    protected virtual IEnumerable<IHoverTip> GetCustomHoverTips()
    {
        if (Keywords.Contains(YachiyoKeywords.Memory))
        {
            yield return HoverTipFactory.FromKeyword(YachiyoKeywords.Memory);

            // 记忆牌一定会生成残响，把残响说明一并挂上
            yield return HoverTipFactory.FromKeyword(YachiyoKeywords.Echo);
        }

        // 涉及哪个形态就挂哪个形态 buff 的提示（与当前实际形态无关）
        if (ShowFormTips.HasFlag(FormTip.Daily))
            yield return HoverTipFactory.FromPower<YachiyoFormPower>();

        if (ShowFormTips.HasFlag(FormTip.Song))
            yield return HoverTipFactory.FromPower<YachiyoSongFormPower>();

        if (ShowFormTips.HasFlag(FormTip.Battle))
            yield return HoverTipFactory.FromPower<YachiyoBattleFormPower>();

        List<DynamicVar> vars = CanonicalVars.ToList();

        if (vars.Any(v => v is PowerVar<YachiyoMelodyPower>))
            yield return HoverTipFactory.FromPower<YachiyoMelodyPower>();

        if (vars.Any(v => v is PowerVar<YachiyoCollaborationPower>))
            yield return HoverTipFactory.FromPower<YachiyoCollaborationPower>();

        if (vars.Any(v => v is PowerVar<YachiyoSavingsPower>))
            yield return HoverTipFactory.FromPower<YachiyoSavingsPower>();
    }

    /// <summary>
    /// 把本场持续强化（例如「碎片」的伤害加成）套到新生成的复制体上。
    /// 卡面数值直接反映成长，玩家能看到数字变化。
    /// </summary>
    protected virtual void ApplyPersistentBuffs(CardModel card)
    {
    }

    /// <summary>本牌涉及哪些形态 —— 涉及哪个就挂哪个形态 buff 的提示。</summary>
    [System.Flags]
    protected enum FormTip
    {
        None = 0,
        Daily = 1,
        Song = 2,
        Battle = 4
    }

    protected virtual FormTip ShowFormTips => FormTip.None;

    protected Creature Self => Owner.Creature;

    /// <summary>
    /// 当前形态。卡牌库 / 奖励预览里用的是 canonical 模型，没有 Owner（访问会抛
    /// CanonicalModelException / NullReferenceException），这类场景一律按日常形态处理。
    /// </summary>
    protected YachiyoFormPower.Form CurrentForm
    {
        get
        {
            try
            {
                return YachiyoFormPower.GetForm(Owner?.Creature);
            }
            catch
            {
                return YachiyoFormPower.Form.Daily;
            }
        }
    }

    // ------------------------------------------------------------------
    // 「记忆」：打出后本牌消耗，并把一张削弱版复制放到抽牌堆底部。
    // 复制体去掉「记忆」词条，改为「虚无 + 消耗」——只能在虚无烧掉前被捞出来用。
    // ------------------------------------------------------------------
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await base.AfterCardPlayed(choiceContext, cardPlay);

        if (cardPlay.Card != this)
            return;

        // 残响：打出后消耗
        if (Keywords.Contains(YachiyoKeywords.Echo))
        {
            // 注意：此处曾有「拾忆」联动（打出残响时把牌堆里的拾忆收回手牌），
            // 但拾忆这张牌已不存在，而残留代码把目标错写成了 YachiyoRecall（流光），
            // 导致打出任意残响都会把流光从牌堆拉回手牌。已移除该调用。
            await CardCmd.Exhaust(choiceContext, this);
            return;
        }

        if (!Keywords.Contains(YachiyoKeywords.Memory))
            return;

        // 先克隆（要求本牌仍在战斗牌堆里），再处理本体
        CardModel echo = CreateClone();
        echo.RemoveKeyword(YachiyoKeywords.Memory);
        echo.AddKeyword(YachiyoKeywords.Echo);
        // 残响的「虚无 / 消耗」由本类钩子实现（见 AfterSideTurnEnd / AfterCardPlayed），
        // 不再额外挂 CardKeyword.Ethereal / Exhaust —— 卡面只显示「残响」一个词条。

        // 幻梦：记忆牌的复制费用 −Amount（层数叠加）
        if (Owner.Creature.GetPower<YachiyoIllusionPower>() is { } illusion && illusion.Amount > 0m)
            echo.EnergyCost.AddThisCombat(-illusion.Amount, reduceOnly: true);

        // 本场持续强化（如「碎片」的伤害加成）要带给复制体
        ApplyPersistentBuffs(echo);

        // 残响计数（供「翻弄」读取）
        await PowerCmd.Apply<Powers.YachiyoEchoCountPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

        // 复制体：抽牌堆底部（带预览动画，参考官方「切断」生成灵魂的写法）
        CardCmd.PreviewCardPileAdd(
            await CardPileCmd.AddGeneratedCardToCombat(echo, PileType.Draw, Owner, CardPilePosition.Bottom));

        // 本体：直接消耗（带消耗动画）
        await CardCmd.Exhaust(choiceContext, this);
    }

    /// <summary>
    /// 残响的「虚无」：回合结束弃手牌之前，把还留在手里的残响消耗掉。
    /// 残响本身不挂 Ethereal 词条（卡面只显示「残响」），行为在这里补上。
    /// </summary>
    /// <summary>
    /// 残响的「虚无」：回合结束时若仍在手牌中，直接消耗。
    /// 用钩子实现而不是挂 CardKeyword.Ethereal，避免卡面多出词条图标。
    /// </summary>
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext,
        MegaCrit.Sts2.Core.Combat.CombatSide side,
        IEnumerable<MegaCrit.Sts2.Core.Entities.Creatures.Creature> participants)
    {
        await base.AfterSideTurnEnd(choiceContext, side, participants);

        if (side != MegaCrit.Sts2.Core.Combat.CombatSide.Player)
            return;

        if (!Keywords.Contains(YachiyoKeywords.Echo))
            return;

        bool inHand = PileType.Hand.GetPile(Owner).Cards.Any(c => ReferenceEquals(c, this));
        if (!inHand)
            return;

        await CardCmd.Exhaust(choiceContext, this, causedByEthereal: true);
    }

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Players.Player player)
    {
        await base.BeforeFlush(choiceContext, player);

        if (player != Owner)
            return;

        List<CardModel> echoes = PileType.Hand.GetPile(player).Cards
            .Where(c => c.Keywords.Contains(YachiyoKeywords.Echo))
            .ToList();

        foreach (CardModel echo in echoes)
            await CardCmd.Exhaust(choiceContext, echo, causedByEthereal: true);
    }

    /// <summary>
    /// 记忆复制体（残响）。
    /// - 新牌：直接看「残响」词条；
    /// - 旧存档：靠 IsClone + 原牌带记忆推断，但**必须自身不再带记忆词条**
    ///   （否则拓印 / 水月复制出来的记忆牌会被误判成残响）。
    /// </summary>
    public static bool IsMemoryEcho(CardModel? card)
        => card != null
           && (card.Keywords.Contains(YachiyoKeywords.Echo)
               || (card is { IsClone: true, CloneOf: { } origin }
                   && origin.Keywords.Contains(YachiyoKeywords.Memory)
                   && !card.Keywords.Contains(YachiyoKeywords.Memory)));

    /// <summary>记忆牌：带「记忆」词条的原牌，或由记忆生成的复制体。</summary>
    public static bool IsMemoryCard(CardModel? card)
        => card != null && (card.Keywords.Contains(YachiyoKeywords.Memory) || IsMemoryEcho(card));

    // ------------------------------------------------------------------
    // 卡面图：优先取 mod 内同 ID 的图，没有就让游戏走原生回落。
    // ------------------------------------------------------------------
    private const string DefaultArt = "res://Yachiyo/images/cards/card.png";

    // 参考辉夜 mod（HinaModsCards）的写法：只维护 images/cards/big/ 一个目录，
    // 卡面小图与大图都从同一个文件取，避免两份资源不同步。
    public override string CustomPortraitPath
        => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath().ExistsOrNull() ?? DefaultArt;

    public override string PortraitPath
        => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath().ExistsOrNull() ?? DefaultArt;

    public override string BetaPortraitPath
        => $"Beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath().ExistsOrNull();
}
