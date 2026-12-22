using LanguageExt;

namespace Day22.MentalOperations;

internal static class ParsingLanguage
{
    extension(string text)
    {
        public Option<int> AsInteger() => Prelude.parseInt(text);

        public Option<int> AsReference(Memory memory) => text.AsInteger().Bind(memory.Recall);
    }

    extension(Option<int> value)
    {
        public Option<MentalOperation> ToOperation(Func<int, MentalOperation> operation) => value.Map(operation);

        public Option<MentalOperation> FuseWith(Option<int> other)
            => from left in value
               from right in other
               select (MentalOperation)new MemoryFusion(left, right);
    }
}