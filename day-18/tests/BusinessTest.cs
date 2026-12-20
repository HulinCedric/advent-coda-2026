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

        var result = _sut.LoadGiftsInSleigh(_john);

        result.Should()
            .BeRight(sleigh => sleigh[_john]
                .Should()
                .Be("Gift: Toy has been loaded!"));
    }

    [Fact]
    public void Gifts_ShouldBeLoadedIntoSleigh_ForManyChildren()
    {
        var jane = new Child("Jane");
        var book = new Gift("Book");
        const string bookBarCode = "456";

        _wishList.Add(_john, _toy);
        _wishList.Add(jane, book);
        _factory.Add(_toy, _manufacturedGift);
        _factory.Add(book, new ManufacturedGift(bookBarCode));
        _inventory.Add(BarCode, _toy);
        _inventory.Add(bookBarCode, book);

        var result = _sut.LoadGiftsInSleigh(_john, jane);

        result.Should()
            .BeRight(sleigh =>
            {
                sleigh[_john].Should().Be("Gift: Toy has been loaded!");
                sleigh[jane].Should().Be("Gift: Book has been loaded!");
            });
    }

    [Fact]
    public void Gifts_ShouldNotBeLoaded_GivenOneOfManyChildrenIsNotOnWishList()
    {
        var jane = new Child("Jane");

        _wishList.Add(_john, _toy);
        _factory.Add(_toy, _manufacturedGift);
        _inventory.Add(BarCode, _toy);

        _sut.LoadGiftsInSleigh(_john, jane)
            .Should()
            .Be(Error.New("Missing gift: Child wasn't nice this year!"));
    }

    [Fact]
    public void Gift_ShouldNotBeLoaded_GivenChildIsNotOnWishList()
        => _sut.LoadGiftsInSleigh(_john)
            .Should()
            .Be(Error.New("Missing gift: Child wasn't nice this year!"));

    [Fact]
    public void Gift_ShouldNotBeLoaded_GivenToyWasNotManufactured()
    {
        _wishList.Add(_john, _toy);

        _sut.LoadGiftsInSleigh(_john)
            .Should()
            .Be(Error.New("Missing gift: Gift wasn't manufactured!"));
    }

    [Fact]
    public void Gift_ShouldNotBeLoaded_GivenToyWasMisplaced()
    {
        _wishList.Add(_john, _toy);
        _factory.Add(_toy, _manufacturedGift);

        _sut.LoadGiftsInSleigh(_john)
            .Should()
            .Be(Error.New("Missing gift: The gift has probably been misplaced by the elves!"));
    }
}