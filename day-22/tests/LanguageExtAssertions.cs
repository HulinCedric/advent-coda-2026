using FluentAssertions.Execution;
using LanguageExt;
using static LanguageExt.Prelude;

namespace Day22.Tests;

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
    private TRight RightValue => subject.Match(Left: _ => default!, Right: right => right);

    private TLeft LeftValue => subject.Match(Left: left => left, Right: _ => default!);

    public AndConstraint<EitherAssertions<TLeft, TRight>> Be(
        TLeft expected,
        string because = "",
        params object[] becauseArgs)
    {
        chain
            .BecauseOf(because, becauseArgs)
            .ForCondition(subject.IsLeft)
            .FailWith(
                "Expected {context:either} to be Left {0}{reason}, but found to be Right {1}.",
                expected,
                RightValue)
            .Then
            .ForCondition(Equals(LeftValue, expected))
            .FailWith(
                "Expected {context:either} to be Left {0}{reason}, but found to be Left {1}.",
                expected,
                LeftValue);

        return new AndConstraint<EitherAssertions<TLeft, TRight>>(this);
    }

    public AndConstraint<EitherAssertions<TLeft, TRight>> Be(
        TRight expected,
        string because = "",
        params object[] becauseArgs)
    {
        chain
            .BecauseOf(because, becauseArgs)
            .ForCondition(subject.IsRight)
            .FailWith(
                "Expected {context:either} to be Right {0}{reason}, but found to be Left {1}.",
                expected,
                LeftValue)
            .Then
            .ForCondition(Equals(RightValue, expected))
            .FailWith(
                "Expected {context:either} to be Right {0}{reason}, but found to be Right {1}.",
                expected,
                RightValue);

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

    public AndConstraint<EitherAssertions<TLeft, TRight>> BeRight(
        Action<TRight> action,
        string because = "",
        params object[] becauseArgs)
    {
        BeRight(because, becauseArgs);
        subject.IfRight(action);

        return new AndConstraint<EitherAssertions<TLeft, TRight>>(this);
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

    public AndConstraint<EitherAssertions<TLeft, TRight>> BeLeft(
        Action<TLeft> action,
        string because = "",
        params object[] becauseArgs)
    {
        BeLeft(because, becauseArgs);
        subject.IfLeft(action);

        return new AndConstraint<EitherAssertions<TLeft, TRight>>(this);
    }
}