using FinancialPlatform.Api.Models;
using FinancialPlatform.Api.Validation;
using FinancialPlatform.Api.Services;
using FinancialPlatform.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// This registers the database context with ASP.NET Core's dependency injection container.
builder.Services.AddDbContext<FinancialPlatformDbContext>( 
    options =>
        options.UseNpgsql(
            builder.Configuration.GetConnectionString(
                "FinancialPlatform")));

// Register dependencies
builder.Services.AddSingleton<IAccountService, AccountService>();

var app = builder.Build();

// GET: Retrieve all accounts
app.MapGet("/api/v1/accounts",
    (IAccountService accountService) =>
{
    return Results.Ok(accountService.GetAll());
});

// GET: Retrieve account by ID
app.MapGet("/api/v1/accounts/{id:int}",
    (int id, IAccountService accountService) =>
{
    var account = accountService.GetById(id);

    if (account is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(account);
});

// POST: Validate account information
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

// POST: Create account
app.MapPost("/api/v1/accounts",
    (CreateAccountRequest request,
     IAccountService accountService) =>
{
    var errors = AccountValidator.Validate(request);

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var account = accountService.Create(request);

    return Results.Created(
        $"/api/v1/accounts/{account.AccountId}",
        account);
});

app.Run();