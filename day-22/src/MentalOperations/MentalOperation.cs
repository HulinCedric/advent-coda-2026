using LanguageExt;

namespace Day22.MentalOperations;

public closed record MentalOperation
{
    public abstract Option<int> Execute();

    public static Option<MentalOperation> Parse(string line, Memory memory)
    {
        return line.Split(' ') switch
        {
            ["@", var value] => Unary(Integer(value), number => new NeuralAmplification(number)),
            ["!", var value] => Unary(Integer(value), number => new TraumaticInversion(number)),
            ["?", var value] => Unary(Integer(value), number => new UnstableDecision(number)),
            ["~", var value] => Unary(Integer(value), number => new MentalCompression(number)),
            ["#", var value] => Unary(Reference(value), number => new MemorialLink(number)),

            [var left, "&", var right] => Fusion(Integer(left), Integer(right)),
            ["#", var left, "&", var right] => Fusion(Reference(left), Integer(right)),
            [var left, "&", "#", var right] => Fusion(Integer(left), Reference(right)),
            ["#", var left, "&", "#", var right] => Fusion(Reference(left), Reference(right)),

            _ => Option<MentalOperation>.None
        };

        Option<int> Reference(string value) => Integer(value).Bind(memory.Recall);
    }

    private static Option<int> Integer(string value) => Prelude.parseInt(value);

    private static Option<MentalOperation> Unary(Option<int> value, Func<int, MentalOperation> operation)
        => value.Map(operation);

    private static Option<MentalOperation> Fusion(Option<int> left, Option<int> right)
        => from leftNumber in left
            from rightNumber in right
            select (MentalOperation)new MemoryFusion(leftNumber, rightNumber);

    protected static Option<int> ToInt(long value)
        => value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : Option<int>.None;
}