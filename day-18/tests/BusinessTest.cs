using LanguageExt.Common;

namespace Sleigh.Test;

public class BusinessTest
{
    private const string BarCode = "123";

    private readonly Factory _factory = new();
    private readonly Inventory _inventory = new();

    private readonly Child _john = new("John");
    private readonly ManufacturedGift _manufacturedGift = new(BarCode);
    private readonly Business _sut;
    private readonly Gift _toy = new("Toy");
    private readonly WishList _wishList = new();

    public BusinessTest() => _sut = new Business(_factory, _inventory, _wishList);

    [Fact]
    public void Gift_ShouldBeLoadedIntoSleigh()
    {
        _wishList.Add(_john, _toy);
        _factory.Add(_toy, _manufacturedGift);
        _inventory.Add(BarCode, _toy);

        var result = _sut.LoadGiftsInSleighSafe(_john);

        result.Should()
            .BeRight(sleigh => sleigh[_john]
                .Should()
                .Be("Gift: Toy has been loaded!"));
    }

    [Fact]
    public void Gift_ShouldNotBeLoaded_GivenChildIsNotOnWishList()
        => _sut.LoadGiftsInSleighSafe(_john)
            .Should()
            .Be(Error.New("Missing gift: Child wasn't nice this year!"));

    [Fact]
    public void Gift_ShouldNotBeLoaded_GivenToyWasNotManufactured()
    {
        _wishList.Add(_john, _toy);

        var act = () => _sut.LoadGiftsInSleigh(_john);
        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("Missing gift: Gift wasn't manufactured!");
    }

    [Fact]
    public void Gift_ShouldNotBeLoaded_GivenToyWasMisplaced()
    {
        _wishList.Add(_john, _toy);
        _factory.Add(_toy, _manufacturedGift);

        var act = () => _sut.LoadGiftsInSleigh(_john);

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("Missing gift: The gift has probably been misplaced by the elves!");
    }
}