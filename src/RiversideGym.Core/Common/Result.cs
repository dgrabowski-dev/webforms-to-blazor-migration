namespace RiversideGym.Core.Common;

/// <summary>Outcome of an operation that can fail for business reasons the user should see.</summary>
public sealed record Result<T>
{
    internal Result(T? value, IReadOnlyList<string> errors)
    {
        Value = value;
        Errors = errors;
    }

    public T? Value { get; }

    public IReadOnlyList<string> Errors { get; }

    public bool Succeeded => Errors.Count == 0;
}

public static class Result
{
    public static Result<T> Success<T>(T value) => new(value, []);

    public static Result<T> Failure<T>(params string[] errors) => new(default, errors);
}
