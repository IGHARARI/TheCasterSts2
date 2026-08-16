using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using TheCaster.TheCasterCode.Character;
using TheCaster.TheCasterCode.Extensions;

namespace TheCaster.TheCasterCode.Potions;

[Pool(typeof(TheCasterPotionPool))]
public abstract class TheCasterPotion : CustomPotionModel
{
    public override string? CustomPackedImagePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();

    public override string? CustomPackedOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}