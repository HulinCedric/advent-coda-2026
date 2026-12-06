using FluentAssertions;
using FluentAssertions.Collections;
using FluentAssertions.Execution;
using LanguageExt;
using static LanguageExt.Prelude;

namespace GQS.Tests;

public static class LanguageExtAssertions
{
    public static OptionAssertions<T> Should<T>(this Option<T> subject) => new(subject, AssertionChain.GetOrCreate());

    public static GenericCollectionAssertions<T> Should<T>(this Seq<T> subject) => subject.AsEnumerable().Should();
}

public sealed class OptionAssertions<T>(Option<T> subject, AssertionChain chain)
{
    public AndConstraint<OptionAssertions<T>> BeSome(T expected, string because = "", params object[] becauseArgs)
    {
        chain
            .BecauseOf(because, becauseArgs)
            .ForCondition(subject.Equals(Some(expected)))
            .FailWith("Expected {context:option} to be Some({0}){reason}, but found {1}.", expected, subject);

        return new AndConstraint<OptionAssertions<T>>(this);
    }

    public AndConstraint<OptionAssertions<T>> BeNone(string because = "", params object[] becauseArgs)
    {
        chain
            .BecauseOf(because, becauseArgs)
            .ForCondition(subject.IsNone)
            .FailWith("Expected {context:option} to be None{reason}, but found {0}.", subject);

        return new AndConstraint<OptionAssertions<T>>(this);
    }
}