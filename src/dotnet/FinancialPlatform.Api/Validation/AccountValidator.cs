using FinancialPlatform.Api.Models;

namespace FinancialPlatform.Api.Validation;

public static class AccountValidator
{
    public static Dictionary<string, string[]> Validate(
        CreateAccountRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.AccountName))
        {
            errors["AccountName"] =
                ["Account name is required."];
        }
        else if (request.AccountName.Length > 100)
        {
            errors["AccountName"] =
                ["Account name cannot exceed 100 characters."];
        }

        if (request.Balance < 0)
        {
            errors["Balance"] =
                ["Opening balance cannot be negative."];
        }

        return errors;
    }
}