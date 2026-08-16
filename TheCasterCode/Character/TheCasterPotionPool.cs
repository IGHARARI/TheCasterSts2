using BaseLib.Abstracts;
using TheCaster.TheCasterCode.Extensions;
using Godot;

namespace TheCaster.TheCasterCode.Character;

public class TheCasterPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => TheCaster.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}