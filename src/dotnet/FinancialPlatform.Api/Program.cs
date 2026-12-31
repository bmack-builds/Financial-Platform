using FinancialPlatform.Api.Models;
using FinancialPlatform.Api.Validation;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var accounts = new List<Account>
{
    new Account
    {
        AccountId = 1001,
        AccountName = "Jane Smith IRA",
        Balance = 125000.00m
    },
    new Account
    {
        AccountId = 1002,
        AccountName = "Jason Duval Individual",
        Balance = 85000.00m
    }
};
// get http all accounts
app.MapGet("/api/v1/accounts", () =>
{
    return Results.Ok(accounts);
});
// get http one account by ID
app.MapGet("/api/v1/accounts/{id:int}", (int id) =>
{
    var account = accounts.FirstOrDefault(a => a.AccountId == id);

    if (account is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(account);
});

// POST: Validate account information without saving
app.MapPost("/api/v1/accounts/validate",
    (CreateAccountRequest request) =>
{
    var errors = AccountValidator.Validate(request);

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    return Results.Ok(new
    {
        IsValid = true,
        Message = "Account information is valid."
    });
});

// POST: Create a new account
app.MapPost("/api/v1/accounts",
    (CreateAccountRequest request) =>
{
    var errors = AccountValidator.Validate(request);

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var nextId = accounts.Max(a => a.AccountId) + 1;

    var account = new Account
    {
        AccountId = nextId,
        AccountName = request.AccountName!.Trim(),
        Balance = request.Balance
    };

    accounts.Add(account);

    return Results.Created(
        $"/api/v1/accounts/{account.AccountId}",
        account);
});

app.Run();