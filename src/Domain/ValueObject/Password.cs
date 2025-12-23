using AuthN.Domain.Models;
using System.Security.Cryptography;
using System.Text;

namespace AuthN.Domain.ValueObject;

public class Password
{
    public string Value { get; }

    private Password(string value)
    {
        Value = HashPassword(value);
    }

    public static Result<Password> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new Result<Password>(Enums.ResultStatus.BadRequest, "Password is required");

        return new Result<Password>(Enums.ResultStatus.Success, string.Empty,new Password(value));
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

}
