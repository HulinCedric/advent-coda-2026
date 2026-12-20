using LanguageExt;
using LanguageExt.Common;

namespace Sleigh;

public class Factory : Dictionary<Gift, ManufacturedGift>
{
    public ManufacturedGift FindManufacturedGift(Gift gift)
    {
        return ContainsKey(gift) ? this[gift] : null;
    }
}

public class Inventory : Dictionary<string, Gift>
{
    public Gift PickUpGift(string barCode)
    {
        return ContainsKey(barCode) ? this[barCode] : null;
    }
}

public class WishList : Dictionary<Child, Gift>
{
    public Either<Error, Gift> IdentifyGift(Child child) => ContainsKey(child) ? this[child] : Error.New("Missing gift: Child wasn't nice this year!");
}