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
            var identified = wishList.IdentifyGift(child);
            if (identified.IsLeft)
                return identified.Map(_ => list);

            var gift = identified.IfLeft(() => null);

            var found = factory.FindManufacturedGift(gift);
            if (found.IsLeft)
                return found.Map(_ => list);

            var manufactured = found.IfLeft(() => null);

            var finalGift = inventory.PickUpGift(manufactured.BarCode);
            if (finalGift is null)
                return Error.New("Missing gift: The gift has probably been misplaced by the elves!");

            list.Add(child, $"Gift: {finalGift.Name} has been loaded!");
        }

        return list;
    }
}