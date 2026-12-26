using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using System.Text.Json.Serialization;
using Wallet.API.Auth;
using Wallet.API.Exceptions;
using Wallet.API.Filters;
using Wallet.API.Middleware;
using Wallet.Application;
using Wallet.Application.Common.Interfaces.Auth;
using Wallet.Application.Common.Interfaces.Infrastructure;
using Wallet.Infrastructure;
using Wallet.Infrastructure.Clients;
using Wallet.Infrastructure.Persistence.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<WalletDbContext>(option =>
    //option.UseSqlServer(builder.Configuration.GetConnectionString("MainConnection")));
    option.UseSqlServer(builder.Configuration.GetConnectionString("WalletDb")));

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<CorrelationIdDelegatingHandler>();
builder.Services
    .AddAuthentication("FakeUser")
    .AddScheme<AuthenticationSchemeOptions, FakeUserAuthenticationHandler>("FakeUser", _ => { });

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});

//configuring payment charge service + polly resilience
builder.Services.AddHttpClient<IPaymentClients, PaymentClient>(client =>
    {
        var url = builder.Configuration["Services:PaymentBaseUrl"] ??
                  throw new InvalidOperationException("Services:PaymentBaseUrl is not configured.");
        client.BaseAddress = new Uri(url);
        client.Timeout = Timeout.InfiniteTimeSpan;
    }).AddHttpMessageHandler<CorrelationIdDelegatingHandler>()
    .AddResilienceHandler("payment-pipeline", (builder, context) =>
    {
        var logger = context.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("PaymentClient.Resilience");
        builder.AddRetry(new HttpRetryStrategyOptions
        {
            MaxRetryAttempts = 2,
            Delay = TimeSpan.FromMilliseconds(200),
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true,
            OnRetry = args =>
            {
                logger.LogWarning("Retry {Attempt} after {Delay}ms: {Reason}", args.AttemptNumber + 1,
                    args.RetryDelay.TotalMilliseconds,
                    args.Outcome.Result?.StatusCode.ToString() ?? args.Outcome.Exception?.Message);
                return ValueTask.CompletedTask;
            }
        });
        builder.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
        {
            SamplingDuration = TimeSpan.FromSeconds(30),
            MinimumThroughput = 5,
            FailureRatio = 0.5,
            BreakDuration = TimeSpan.FromSeconds(30),
            OnOpened = args =>
            {
                logger.LogError("Circuit OPEN for {Seconds}s:{Reason}", args.BreakDuration.TotalSeconds,
                    args.Outcome.Result?.StatusCode.ToString() ?? args.Outcome.Exception?.Message);
                return ValueTask.CompletedTask;
            },
            OnHalfOpened = _ =>
            {
                logger.LogWarning("Circuit Half-Open _ allowing 1 trial call");
                return ValueTask.CompletedTask;
            },
            OnClosed = _ =>
            {
                logger.LogInformation("Circuit CLOSED _ Payment.Api healthy again");
                return ValueTask.CompletedTask;
            }
        });
        builder.AddTimeout(TimeSpan.FromSeconds(5));
    });


builder.Services.AddWalletApplication();
builder.Services.AddWalletInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();


builder.Services.AddScoped<IdempotentActionFilter>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Wallet API",
        Version = "v1"
    });
});

var app = builder.Build();
app.UseMiddleware<CorrelationIdMiddleware>();


// Configure the HTTP request pipeline.
app.UseExceptionHandler();
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.Use(async (ctx, next) =>
{
    ctx.Request.EnableBuffering();
    await next();
});
app.MapControllers();

app.Run();