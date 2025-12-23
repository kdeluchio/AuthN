using AuthN.Domain.Enums;
using AuthN.Domain.Models;

namespace AuthN.Infra.Extensions;

public static class ResultExtensions
{

    public static IResult ToHttpResults(this Result result)
    {
        return result.Status switch
        {
            ResultStatus.Success => Results.Ok(result),
            ResultStatus.BadRequest => Results.BadRequest(result.Message),
            ResultStatus.NotFound => Results.NotFound(),
            ResultStatus.Conflict => Results.Conflict(result.Message),
            ResultStatus.Unauthorized => Results.Unauthorized(),
            ResultStatus.Forbidden => Results.Forbid(),
            _ => Results.InternalServerError(result.Message)
        };

    }

}
