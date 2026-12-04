using BaseLib.Abstracts;
using Godot;
using Yachiyo.Extensions;

namespace Yachiyo.Character;

public class YachiyoRelicPool : CustomRelicPoolModel
{
    public override string EnergyColorName => YachiyoCharacter.CharacterId;

    public override Color LabOutlineColor => YachiyoCharacter.Color;

    public override string BigEnergyIconPath => "big_energy.png".CharacterUiPath().ExistsOrNull();

    public override string TextEnergyIconPath => "text_energy.png".CharacterUiPath().ExistsOrNull();
}
