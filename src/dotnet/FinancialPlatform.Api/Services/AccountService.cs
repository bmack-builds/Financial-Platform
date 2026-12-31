using FinancialPlatform.Api.Models;

namespace FinancialPlatform.Api.Services;

public class AccountService : IAccountService
{
    private readonly List<Account> _accounts = new()
    {
        new Account
        {
            AccountId = 1001,
            AccountName = "Retirement Portfolio",
            Balance = 125000.00m
        },
        new Account
        {
            AccountId = 1002,
            AccountName = "Investment Portfolio",
            Balance = 85000.00m
        }
    };

    public IEnumerable<Account> GetAll()
    {
        return _accounts;
    }

    public Account? GetById(int id)
    {
        return _accounts.FirstOrDefault(
            a => a.AccountId == id);
    }

    public Account Create(CreateAccountRequest request)
    {
        var nextId = _accounts.Max(a => a.AccountId) + 1;

        var account = new Account
        {
            AccountId = nextId,
            AccountName = request.AccountName!.Trim(),
            Balance = request.Balance
        };

        _accounts.Add(account);

        return account;
    }
}