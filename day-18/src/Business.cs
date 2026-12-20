using LanguageExt;
using LanguageExt.Common;

namespace Sleigh;

public class Business(Factory factory, Inventory inventory, WishList wishList)
{
    public Either<Error, Sleigh> LoadGiftsInSleigh(params Child[] children)
    {
        var list = new Sleigh();

        foreach (var child in children)
        {
            var loaded = LoadGift(child);
            if (loaded.IsLeft)
                return loaded.Map(_ => list);

            list.Add(child, loaded.IfLeft(() => null));
        }

        return list;
    }

    private Either<Error, string> LoadGift(Child child)
        => from gift in wishList.IdentifyGift(child)
            from manufactured in factory.FindManufacturedGift(gift)
            from finalGift in inventory.PickUpGift(manufactured.BarCode)
            select $"Gift: {finalGift.Name} has been loaded!";
}