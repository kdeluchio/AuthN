using AuthN.Domain.Enums;
using AuthN.Domain.Models;
using AuthN.Domain.Services;
using AuthN.Domain.ValueObject;
using AuthN.Infra.Repositories;

namespace AuthN.Application.Services;

public class LoginService : ILoginService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenGenerator;
    public LoginService(IUserRepository userRepository, IJwtTokenService jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<Result<LoginCredentials>> LoginAsync(string paramEmail, string paramPassword)
    {
        var email = Email.Create(paramEmail);
         if (!email.IsSuccess())
            return new Result<LoginCredentials>(email.Status, email.Message);

        var password = Password.Create(paramPassword);
        if (!password.IsSuccess())
            return new Result<LoginCredentials>(password.Status, password.Message);

        var user = await _userRepository.GetByEmailAsync(email.Data.Value);
        if (user == null)
            return new Result<LoginCredentials>(ResultStatus.NotFound, "User is not found");

        if (!user.IsActive)
            return new Result<LoginCredentials>(ResultStatus.Unauthorized, "User is inactive");
        
        if (password.Data.Value != user.PasswordHash)
            return new Result<LoginCredentials>(ResultStatus.Unauthorized, "Invalid user or password");
        
        var token = _jwtTokenGenerator.GenerateToken(user);
        return new Result<LoginCredentials>(ResultStatus.Success, string.Empty, new LoginCredentials(token));
    }
}
