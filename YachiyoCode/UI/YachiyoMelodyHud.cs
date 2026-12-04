#nullable enable
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using Yachiyo.Powers;

namespace Yachiyo.UI;

/// 旋律 HUD：战斗界面左侧的小音符 + 「当前/上限」
public sealed partial class YachiyoMelodyHud : Control
{
	private const float IconSize = 48f;
	private const float PanelWidth = 72f;
	private const float PanelHeight = 82f;

	private static readonly Color DailyTint = new(0.55f, 0.78f, 0.98f);
	private static readonly Color SongTint = new(0.98f, 0.85f, 0.45f);
	private static readonly Color BattleTint = new(0.45f, 0.88f, 0.72f);

	/// <summary>当前形态决定的配色（日常蓝 / 歌姬金 / 协作青绿）。</summary>
	private Color NoteTint = new(0.55f, 0.78f, 0.98f);

	private Player? _player;
	private Label? _value;
	private int _shownAmount = int.MinValue;

	private YachiyoMelodyHud()
	{
	}

	public static YachiyoMelodyHud Create(Player player)
	{
		return new YachiyoMelodyHud
		{
			_player = player,
			Size = new Vector2(PanelWidth, PanelHeight),
		};
	}

	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		ClipContents = false;

		_value = new Label
		{
			MouseFilter = MouseFilterEnum.Ignore,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Position = new Vector2(0f, IconSize + 2f),
			Size = new Vector2(PanelWidth, PanelHeight - IconSize - 2f),
		};
		_value.AddThemeFontSizeOverride("font_size", 20);
		_value.AddThemeColorOverride("font_color", NoteTint);
		_value.AddThemeColorOverride("font_outline_color", new Color(0f, 0f, 0f, 0.9f));
		_value.AddThemeConstantOverride("outline_size", 6);
		_value.Text = "0";
		AddChild(_value);

		SetProcess(true);
	}

	public override void _Process(double delta)
	{
		Creature? creature = ResolveCreature();
		if (creature == null)
		{
			if (Visible)
				Visible = false;
			return;
		}

		if (!Visible)
			Visible = true;

		int melody = (int)YachiyoMelodyPower.GetAmount(creature);

		if (_value != null && melody != _shownAmount)
		{
			_shownAmount = melody;
			_value.Text = melody.ToString();
			_value.AddThemeColorOverride("font_color", NoteTint);
		}

		Color tint = YachiyoFormPower.GetForm(creature) switch
		{
			YachiyoFormPower.Form.Song => SongTint,
			YachiyoFormPower.Form.Battle => BattleTint,
			_ => DailyTint,
		};

		if (tint != NoteTint)
		{
			NoteTint = tint;
			_shownAmount = int.MinValue;
			QueueRedraw();
		}
	}

	private Creature? ResolveCreature()
	{
		Player? player = _player;
		if (player == null)
			return null;

		if (LocalContext.NetId.HasValue && !LocalContext.IsMe(player))
			return null;

		if (CombatManager.Instance is not { IsInProgress: true })
			return null;

		Creature? creature = player.Creature;
		if (creature == null || !creature.IsAlive)
			return null;

		return creature;
	}

	/// <summary>画一个音符：符头（实心椭圆）+ 符干 + 符尾。</summary>
	public override void _Draw()
	{
		float cx = PanelWidth * 0.5f;
		float cy = IconSize * 0.5f;

		// 符头：用两个圆叠成椭圆
		Vector2 head = new(cx - 4f, cy + 8f);
		DrawCircle(head, 7.5f, NoteTint);
		DrawCircle(head + new Vector2(5f, -1.5f), 5.5f, NoteTint);

		// 符干
		DrawLine(head + new Vector2(9f, -2f), head + new Vector2(9f, -20f), NoteTint, 3f, true);

		// 符尾（一条下弯的小弧，用折线近似）
		Vector2 top = head + new Vector2(9f, -20f);
		DrawLine(top, top + new Vector2(9f, 5f), NoteTint, 2.5f, true);
		DrawLine(top + new Vector2(9f, 5f), top + new Vector2(13f, 12f), NoteTint, 2.5f, true);
	}
}
