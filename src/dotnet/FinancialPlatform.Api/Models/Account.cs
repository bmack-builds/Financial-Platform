namespace FinancialPlatform.Api.Models;

public class Account
{
    public int AccountId { get; set; }

    public string AccountName { get; set; } = string.Empty;

    public decimal Balance { get; set; }
}