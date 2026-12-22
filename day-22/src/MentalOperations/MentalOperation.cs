using LanguageExt;

namespace Day22.MentalOperations;

public closed record MentalOperation
{
    public abstract Option<int> Execute();

    public static Option<MentalOperation> Parse(string line, Memory memory)
        => line.Split(' ') switch
        {
            ["@", var value] => value.AsInteger().ToOperation(number => new NeuralAmplification(number)),
            ["!", var value] => value.AsInteger().ToOperation(number => new TraumaticInversion(number)),
            ["?", var value] => value.AsInteger().ToOperation(number => new UnstableDecision(number)),
            ["~", var value] => value.AsInteger().ToOperation(number => new MentalCompression(number)),
            ["#", var value] => value.AsReference(memory).ToOperation(number => new MemorialLink(number)),

            [var left, "&", var right] => left.AsInteger().FuseWith(right.AsInteger()),
            ["#", var left, "&", var right] => left.AsReference(memory).FuseWith(right.AsInteger()),
            [var left, "&", "#", var right] => left.AsInteger().FuseWith(right.AsReference(memory)),
            ["#", var left, "&", "#", var right] => left.AsReference(memory).FuseWith(right.AsReference(memory)),

            _ => Option<MentalOperation>.None
        };

    protected static Option<int> ToInt(long value)
        => value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : Option<int>.None;
}