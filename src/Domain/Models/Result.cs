using AuthN.Domain.Enums;

namespace AuthN.Domain.Models;

public class Result<T> : Result
{
    public T? Data { get; init; }

    public Result(ResultStatus status, string message)
    : base(status, message)
    {
    }

    public Result(ResultStatus status, string message, T data)
        : base(status, message)
    {
        Data = data;
    }

}

public class Result
{
    public ResultStatus Status { get; init; }
    public string Message { get; init; }

    public Result(ResultStatus status, string message)
    {
        Status = status;
        Message = message;
    }

    public bool IsSuccess() => Status == ResultStatus.Success;
}

