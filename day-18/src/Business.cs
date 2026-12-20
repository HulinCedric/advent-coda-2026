using LanguageExt;
using LanguageExt.Common;
using static LanguageExt.Prelude;

namespace Sleigh;

public class Business(Factory factory, Inventory inventory, WishList wishList)
{
    public Either<Error, Sleigh> LoadGiftsInSleigh(params Child[] children)
        => toSeq(children)
            .Traverse(LoadGift)
            .As()
            .Map(Sleigh.WithLoads);

    private Either<Error, (Child child, string gift)> LoadGift(Child child)
        => from gift in wishList.IdentifyGift(child)
            from manufactured in factory.FindManufacturedGift(gift)
            from finalGift in inventory.PickUpGift(manufactured.BarCode)
            select (child, $"Gift: {finalGift.Name} has been loaded!");
}