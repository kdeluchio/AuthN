using AuthN.Domain.Entities;

namespace AuthN.Domain.Services;

public interface IJwtTokenService
{
    public string GenerateToken(User user);
}
