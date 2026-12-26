using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Payment.API.Exceptions;
using Payment.API.Filters;
using Payment.Application;
using Payment.Infrastructure;
using Payment.Infrastructure.Persistence;
using System.Text.Json.Serialization;
using Payment.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<PaymentDbContext>(option =>
    option.UseSqlServer(builder.Configuration.GetConnectionString("PaymentDb")));


builder.Services.AddHttpContextAccessor();
//builder.Services
//    .AddAuthentication("FakeUser") //how put off or on
//    .AddScheme<AuthenticationSchemeOptions, FakeUserAuthenticationHandler>("FakeUser", _ => { });

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});
builder.Services.AddPaymentApplication();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddScoped<IdempotentActionFilter>();
builder.Services.AddPaymentInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Payment API",
        Version = "v1"
    });
});
var app = builder.Build();
app.UseMiddleware<CorrelationIdMiddleware>();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.UseHttpsRedirection();


app.UseAuthentication();
app.UseAuthorization();
app.Use(async (ctx, next) =>
{
    ctx.Request.EnableBuffering();
    await next();
});
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();