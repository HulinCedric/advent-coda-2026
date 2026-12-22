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
    }
}