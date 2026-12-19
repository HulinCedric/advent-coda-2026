using FluentAssertions;

namespace Day16.Tests;

public class UpsideDownMessageShould
{
    private const string InterceptedMessage = """
                                          *~/~/~/*~/~~*~/**~/*/~~**//*~**//*~/~/*/*~**/**/*/*~*//~**/*/***//*~**/**~/~/**/~*/***
                                          ~**/*/~/*~*/**~/**/***/*/~~**//*~**/*/***
                                          ~*/*//*~**/*~/**/***/***/*/~~**//*~~*/*/*~*/***/~~~/~*/~*/*//**~*/**~/**/*~*
                                          ***~/*/~*~*/~*/*~
                                          """;

    [Fact]
    public void Decode_the_intercepted_message()
        => UpsideDownMessage.Decode(InterceptedMessage)
            .Should()
            .Be(
                """
                ATTAQUEZ L ATELIER DES LUTINS
                DETRUISEZ LES
                NE LAISSEZ PERSONNE FUIR
                VECNA
                """);
}