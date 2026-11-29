using Core.Abstractions.Errors;

namespace Core.Abstractions.Results;

public record ResultBase
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error? Error { get; }

    protected ResultBase(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static ResultBase Success() => new(true, null);
    public static ResultBase Failure(Error error) => new(false, error ?? throw new ArgumentNullException(nameof(error)));

    public static implicit operator ResultBase(Error error) => Failure(error);
}

public record ResultBase<T> : ResultBase
{
    public T? Value { get; }

    private ResultBase(T value) : base(true, null) => Value = value;
    private ResultBase(Error error) : base(false, error) { }

    public static implicit operator ResultBase<T>(T value) => new(value);

    public static implicit operator ResultBase<T>(Error error) => new(error);
}