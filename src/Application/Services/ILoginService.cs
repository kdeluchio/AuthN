using AuthN.Domain.Models;
using AuthN.Domain.ValueObject;

namespace AuthN.Application.Services;

public interface ILoginService
{
    Task<Result<LoginCredentials>> LoginAsync(string email, string password);
}
