using AuthN.Domain.Entities;

namespace AuthN.Infra.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
}
