using BaseLib.Abstracts;
using Yachiyo.Extensions;

namespace Yachiyo.Character;

public class YachiyoPotionPool : CustomPotionPoolModel
{
    public override string BigEnergyIconPath => "big_energy.png".CharacterUiPath().ExistsOrNull();

    public override string TextEnergyIconPath => "text_energy.png".CharacterUiPath().ExistsOrNull();
}
