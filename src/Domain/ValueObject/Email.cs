using AuthN.Domain.Models;
using System.Net.Mail;

namespace AuthN.Domain.ValueObject;

public sealed class Email
{
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }
    
    public static Result<Email> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new Result<Email>(Enums.ResultStatus.BadRequest, "Email is required");

        try
        {
            var email = new MailAddress(value);
            return new Result<Email>(Enums.ResultStatus.Success, string.Empty, new Email(email.Address));
        }
        catch
        {
            return new Result<Email>(Enums.ResultStatus.BadRequest, "Email is invalid");
        }
    }
}
