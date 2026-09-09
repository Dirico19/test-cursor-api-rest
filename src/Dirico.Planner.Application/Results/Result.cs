namespace Dirico.Planner.Application.Results;

public interface IResult
{
    bool IsSuccess { get; }
    bool IsFailure => !IsSuccess;
    string Code { get; }
    string Message { get; }
    IReadOnlyDictionary<string, string[]>? Errors { get; }
}

public sealed class Result<T> : IResult
{
    private Result(
        T? value,
        bool isSuccess,
        string code,
        string message,
        IReadOnlyDictionary<string, string[]>? errors)
    {
        Value = value;
        IsSuccess = isSuccess;
        Code = code;
        Message = message;
        Errors = errors;
    }

    public T? Value { get; }
    public bool IsSuccess { get; }
    public string Code { get; }
    public string Message { get; }
    public IReadOnlyDictionary<string, string[]>? Errors { get; }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value, true, ResultCodes.Success, string.Empty, null);
    }

    public static Result<T> Failure(string code, string message, IReadOnlyDictionary<string, string[]>? errors = null)
    {
        return new Result<T>(default, false, code, message, errors);
    }
}

public static class Result
{
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);

    public static Result<T> Failure<T>(string code, string message, IReadOnlyDictionary<string, string[]>? errors = null)
        => Result<T>.Failure(code, message, errors);
}
