#nullable enable
using BaseLib.Patches.UI;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using Yachiyo.Character;

namespace Yachiyo.UI;

/// 把旋律 HUD 挂到战斗界面
public static class YachiyoCombatHud
{
	private static bool _registered;

	public static void Register()
	{
		if (_registered)
			return;

		_registered = true;
		ExtraCombatUi.RegisterCombatUiElement(CreateMelodyHud, ExtraCombatUi.CombatUiPositioning.Left);
	}

	private static Control? CreateMelodyHud(NCombatUi ui, Player player, CombatState combatState)
	{
		if (player.Character is not YachiyoCharacter)
			return null;

		if (LocalContext.NetId.HasValue && !LocalContext.IsMe(player))
			return null;

		YachiyoMelodyHud hud = YachiyoMelodyHud.Create(player);
		ui.AddChild(hud);
		return hud;
	}
}
