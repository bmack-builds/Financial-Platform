namespace FinancialPlatform.Api.Models;

public class CreateAccountRequest
{
    public string? AccountName { get; set; } // string? allows the account name to be nul

    public decimal Balance { get; set; }
}