namespace E_Commerce.Application.Common;

public class Result
{

    public bool IsSuccess { get; set; }
    public IReadOnlyList<Error> Errors { get; set; }
    public Result(bool isSuccess, IReadOnlyList<Error> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public static Result Ok() => new(true, Array.Empty<Error>());
    public static Result Fail(Error error) => new(false, new[] { error });
    public static Result Fail(IReadOnlyList<Error> errors) => new(false, errors);
   
}

public class Result<TValue> : Result
{
    private readonly TValue _value;
    public TValue data => IsSuccess ? _value : throw new InvalidOperationException("Cannot access the value of the falied result");

    public Result(TValue value) : base(true, Array.Empty<Error>())
    {
        _value = value;
    }
    public Result(Error error) :base(false, new[] {error})
    {
        _value = default!;
    }
    public Result(IReadOnlyList<Error> errors) :base(false, errors)
    {
        _value = default!;
    }
    public static Result<TValue> Ok(TValue value) => new(value);
    public static Result<TValue> Fail(Error error) => new(error);
    public static Result<TValue> Fail(IReadOnlyList<Error> errors) => new(errors);

    public static implicit operator Result<TValue>(TValue value) => Ok(value);
}
