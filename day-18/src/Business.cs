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
            .Map(loads => new Sleigh(loads));

    private Either<Error, KeyValuePair<Child, string>> LoadGift(Child child)
        => from gift in wishList.IdentifyGift(child)
            from manufactured in factory.FindManufacturedGift(gift)
            from finalGift in inventory.PickUpGift(manufactured.BarCode)
            select KeyValuePair.Create(child, $"Gift: {finalGift.Name} has been loaded!");
}