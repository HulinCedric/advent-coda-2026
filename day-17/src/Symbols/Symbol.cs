namespace Detector.Symbols;

internal closed record Symbol
{
    public abstract int Energy { get; }

    public static Symbol Recognize(char character)
        => character switch
        {
            >= Letter.First and <= Letter.Last => new Letter(character),
            >= Digit.First and <= Digit.Last => new Digit(character),
            Boost.Character => new Boost(),
            Drain.Character => new Drain(),
            _ => new Noise()
        };
}