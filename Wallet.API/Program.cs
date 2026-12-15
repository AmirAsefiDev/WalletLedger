using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Wallet.API.Auth;
using Wallet.API.Exceptions;
using Wallet.API.Filters;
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
builder.Services
    .AddAuthentication("FakeUser")
    .AddScheme<AuthenticationSchemeOptions, FakeUserAuthenticationHandler>("FakeUser", _ => { });

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});
builder.Services.AddWalletApplication();
builder.Services.AddWalletInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
//configuring payment charge service
builder.Services.AddHttpClient<IPaymentClients, PaymentClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:PaymentBaseUrl"]) ??
                         throw new InvalidOperationException("Services:PaymentBaseUrl is not configured.");
    client.Timeout = TimeSpan.FromSeconds(10);
});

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