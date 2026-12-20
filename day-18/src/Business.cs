using LanguageExt;
using LanguageExt.Common;
using static LanguageExt.Prelude;

namespace Sleigh;

public class Business(Factory factory, Inventory inventory, WishList wishList)
{
    public Either<Error, Sleigh> LoadGiftsInSleigh(params Child[] children)
        => toSeq(children)
            .Traverse(child => LoadGift(child).Map(loaded => (child, loaded)))
            .As()
            .Map(ToSleigh);

    private static Sleigh ToSleigh(Seq<(Child Child, string Loaded)> loads)
    {
        var sleigh = new Sleigh();
        foreach (var (child, loaded) in loads)
        {
            sleigh.Add(child, loaded);
        }

        return sleigh;
    }

    private Either<Error, string> LoadGift(Child child)
        => from gift in wishList.IdentifyGift(child)
            from manufactured in factory.FindManufacturedGift(gift)
            from finalGift in inventory.PickUpGift(manufactured.BarCode)
            select $"Gift: {finalGift.Name} has been loaded!";
}