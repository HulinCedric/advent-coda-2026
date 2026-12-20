using LanguageExt;
using LanguageExt.Common;

namespace Sleigh;

public class Business(Factory factory, Inventory inventory, WishList wishList)
{
    public Either<Error, Sleigh> LoadGiftsInSleighSafe(params Child[] children)
    {
        try
        {
            var list = new Sleigh();

            foreach (var child in children)
            {
                var gift = wishList.IdentifyGift(child);
                if (gift is null)
                    return Error.New("Missing gift: Child wasn't nice this year!");

                var manufactured = factory.FindManufacturedGift(gift);
                if (manufactured is null)
                    throw new InvalidOperationException("Missing gift: Gift wasn't manufactured!");

                var finalGift = inventory.PickUpGift(manufactured.BarCode);
                if (finalGift is null)
                    throw new InvalidOperationException(
                        "Missing gift: The gift has probably been misplaced by the elves!");

                list.Add(child, $"Gift: {finalGift.Name} has been loaded!");
            }

            return list;
        }
        catch (Exception ex)
        {
            return Error.New(ex.Message);
        }
    }
}