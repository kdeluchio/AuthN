using AuthN.Application.Services;
using AuthN.Infra.Extensions;

namespace AuthN.Api.Login;

public static class LoginEndpoints
{

    public static void MapLoginEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/login", async (LoginRequest request, ILoginService loginService) =>
        {
            var result = await loginService.LoginAsync(request.Email, request.Password);
            return result.ToHttpResults();
        });
    }
}
