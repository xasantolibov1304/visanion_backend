namespace Visanion.Common.Domain;

public class Result<TValue> : Result
{
    private readonly TValue? _data;

    protected internal Result(TValue? data, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        _data = data;
    }

    public TValue Data => IsSuccess
        ? _data!
        : throw new InvalidOperationException("The data of a failed result cannot be accessed");

    public static implicit operator Result<TValue>(TValue? data) =>
        data is not null ? Success(data) : Failure<TValue>(Error.NullValue);
}
