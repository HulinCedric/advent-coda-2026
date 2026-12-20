using FluentAssertions;
using FluentAssertions.Execution;
using LanguageExt;
using static LanguageExt.Prelude;

namespace Sleigh.Test;

public static class LanguageExtAssertions
{
    public static OptionAssertions<T> Should<T>(this Option<T> subject) => new(subject, AssertionChain.GetOrCreate());

    public static EitherAssertions<TLeft, TRight> Should<TLeft, TRight>(this Either<TLeft, TRight> subject)
        => new(subject, AssertionChain.GetOrCreate());
}

public sealed class OptionAssertions<T>(Option<T> subject, AssertionChain chain)
{
    public AndConstraint<OptionAssertions<T>> Be(T expected, string because = "", params object[] becauseArgs)
    {
        chain
            .BecauseOf(because, becauseArgs)
            .ForCondition(subject.Equals(Some(expected)))
            .FailWith("Expected {context:option} to be {0}{reason}, but found {1}.", expected, subject);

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

public sealed class EitherAssertions<TLeft, TRight>(Either<TLeft, TRight> subject, AssertionChain chain)
{
    public AndConstraint<EitherAssertions<TLeft, TRight>> Be(
        Either<TLeft, TRight> expected,
        string because = "",
        params object[] becauseArgs)
    {
        chain
            .BecauseOf(because, becauseArgs)
            .ForCondition(subject.Equals(expected))
            .FailWith("Expected {context:either} to be {0}{reason}, but found {1}.", expected, subject);

        return new AndConstraint<EitherAssertions<TLeft, TRight>>(this);
    }

    public AndWhichConstraint<EitherAssertions<TLeft, TRight>, TRight> BeRight(
        string because = "",
        params object[] becauseArgs)
    {
        chain
            .BecauseOf(because, becauseArgs)
            .ForCondition(subject.IsRight)
            .FailWith("Expected {context:either} to be Right{reason}, but found {0}.", subject);

        return new AndWhichConstraint<EitherAssertions<TLeft, TRight>, TRight>(this, RightValue);
    }

    public AndWhichConstraint<EitherAssertions<TLeft, TRight>, TRight> BeRight(
        TRight expected,
        string because = "",
        params object[] becauseArgs)
    {
        chain
            .BecauseOf(because, becauseArgs)
            .ForCondition(subject.Match(Left: _ => false, Right: right => Equals(right, expected)))
            .FailWith("Expected {context:either} to be Right {0}{reason}, but found {1}.", expected, subject);

        return new AndWhichConstraint<EitherAssertions<TLeft, TRight>, TRight>(this, RightValue);
    }

    public AndWhichConstraint<EitherAssertions<TLeft, TRight>, TLeft> BeLeft(
        string because = "",
        params object[] becauseArgs)
    {
        chain
            .BecauseOf(because, becauseArgs)
            .ForCondition(subject.IsLeft)
            .FailWith("Expected {context:either} to be Left{reason}, but found {0}.", subject);

        return new AndWhichConstraint<EitherAssertions<TLeft, TRight>, TLeft>(this, LeftValue);
    }

    public AndWhichConstraint<EitherAssertions<TLeft, TRight>, TLeft> BeLeft(
        TLeft expected,
        string because = "",
        params object[] becauseArgs)
    {
        chain
            .BecauseOf(because, becauseArgs)
            .ForCondition(subject.Match(Left: left => Equals(left, expected), Right: _ => false))
            .FailWith("Expected {context:either} to be Left {0}{reason}, but found {1}.", expected, subject);

        return new AndWhichConstraint<EitherAssertions<TLeft, TRight>, TLeft>(this, LeftValue);
    }

    private TRight RightValue => subject.Match(Left: _ => default!, Right: right => right);

    private TLeft LeftValue => subject.Match(Left: left => left, Right: _ => default!);
}