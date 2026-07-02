using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using PtlWallet.Application;
using PtlWallet.Application.ExchangeRates;
using PtlWallet.Application.Wallets;
using PtlWallet.Domain.ExchangeRates;
using PtlWallet.Domain.Wallets;
using PtlWallet.Ecb;
using PtlWallet.Infrastructure;
using PtlWallet.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("WalletDb")
    ?? throw new InvalidOperationException("Connection string 'WalletDb' is required.");

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddEcbIntegration(builder.Configuration);

builder.Services.AddHangfire(configuration =>
    configuration.UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connectionString)));

if (builder.Configuration.GetValue("Jobs:RunWorkerInApi", builder.Environment.IsDevelopment()))
{
    builder.Services.AddHangfireServer();
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var (statusCode, title) = exception switch
        {
            WalletNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request"),
            ExchangeRateProviderException => (StatusCodes.Status424FailedDependency, "Exchange rate provider failed"),
            ExchangeRatesUnavailableException => (StatusCodes.Status424FailedDependency, "Exchange rates unavailable"),
            MissingExchangeRateException => (StatusCodes.Status422UnprocessableEntity, "Exchange rate unavailable"),
            InsufficientFundsException => (StatusCodes.Status409Conflict, "Insufficient funds"),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Concurrent wallet update"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected server error")
        };

        context.Response.StatusCode = statusCode;

        await Results.Problem(
                title: title,
                detail: app.Environment.IsDevelopment() ? exception?.Message : null,
                statusCode: statusCode)
            .ExecuteAsync(context);
    });
});

app.UseCors("Frontend");

if (builder.Configuration.GetValue("Jobs:ExposeDashboard", builder.Environment.IsDevelopment()))
{
    app.UseHangfireDashboard("/jobs");
}

app.MapGet("/api/wallets", async (WalletService walletService, CancellationToken cancellationToken) =>
        Results.Ok(await walletService.GetAllAsync(cancellationToken)))
    .WithName("GetWallets");

app.MapPost("/api/wallets", async (
        CreateWalletRequest request,
        WalletService walletService,
        CancellationToken cancellationToken) =>
    {
        var wallet = await walletService.CreateAsync(request, cancellationToken);
        return Results.Created($"/api/wallets/{wallet.Id}", wallet);
    })
    .WithName("CreateWallet");

app.MapGet("/api/wallets/{walletId:guid}", async (
        Guid walletId,
        string? currency,
        WalletService walletService,
        CancellationToken cancellationToken) =>
        Results.Ok(await walletService.GetBalanceAsync(walletId, currency, cancellationToken)))
    .WithName("GetWalletBalance");

app.MapGet("/api/wallets/{walletId:guid}/transactions", async (
        Guid walletId,
        WalletService walletService,
        CancellationToken cancellationToken) =>
        Results.Ok(await walletService.GetTransactionsAsync(walletId, cancellationToken)))
    .WithName("GetWalletTransactions");

app.MapPost("/api/wallets/{walletId:guid}/modifybalance", async (
        Guid walletId,
        decimal amount,
        string currency,
        PtlWallet.Domain.Wallets.BalanceOperation operation,
        WalletService walletService,
        CancellationToken cancellationToken) =>
        Results.Ok(await walletService.ModifyBalanceAsync(
            walletId,
            new ModifyWalletBalanceRequest(amount, currency, operation),
            cancellationToken)))
    .WithName("ModifyWalletBalance");

app.MapGet("/api/exchange-rates", async (
        ExchangeRateImportService exchangeRateImportService,
        CancellationToken cancellationToken) =>
        Results.Ok(await exchangeRateImportService.GetLatestAsync(cancellationToken)))
    .WithName("GetExchangeRates");

app.MapPost("/api/exchange-rates/import", async (
        ExchangeRateImportService exchangeRateImportService,
        CancellationToken cancellationToken) =>
    {
        await exchangeRateImportService.ImportLatestAsync(cancellationToken);
        return Results.Accepted();
    })
    .WithName("ImportExchangeRates");

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }))
    .WithName("Health");

if (builder.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<WalletDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (builder.Configuration.GetValue("Jobs:RegisterRecurringJobs", builder.Environment.IsDevelopment()))
{
    RecurringJob.AddOrUpdate<ExchangeRateImportService>(
        "import-ecb-rates",
        service => service.ImportLatestAsync(CancellationToken.None),
        builder.Configuration.GetValue("Jobs:ExchangeRateImportCron", Cron.Daily()));
}

app.Run();

public partial class Program;
