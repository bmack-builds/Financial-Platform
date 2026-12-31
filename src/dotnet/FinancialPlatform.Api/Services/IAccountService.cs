using FinancialPlatform.Api.Models;

namespace FinancialPlatform.Api.Services;

public interface IAccountService
{
    IEnumerable<Account> GetAll();

    Account? GetById(int id);

    Account Create(CreateAccountRequest request);
}