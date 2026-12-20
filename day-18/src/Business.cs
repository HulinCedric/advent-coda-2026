using LanguageExt;
using LanguageExt.Common;
using static LanguageExt.Prelude;

namespace Sleigh;

public class Business(Factory factory, Inventory inventory, WishList wishList)
{
    public Either<Error, Sleigh> LoadGiftsInSleigh(params Child[] children)
        => toSeq(children)
            .Traverse(child => LoadGift(child).Map(loaded => KeyValuePair.Create(child, loaded)))
            .As()
            .Map(loads => new Sleigh(loads));

    private Either<Error, string> LoadGift(Child child)
        => from gift in wishList.IdentifyGift(child)
            from manufactured in factory.FindManufacturedGift(gift)
            from finalGift in inventory.PickUpGift(manufactured.BarCode)
            select $"Gift: {finalGift.Name} has been loaded!";
}