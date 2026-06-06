using Epoch.Api.Auth;
using Epoch.Api.Endpoints;
using Epoch.Api.Middleware;
using Epoch.Api.RateLimiting;
using Epoch.Core.Validation;
using Epoch.Infrastructure;
using Epoch.Infrastructure.Data;
using Epoch.Infrastructure.Security;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddEpochInfrastructure(builder.Configuration);
builder.Services.AddValidatorsFromAssemblyContaining<SignupRequestValidator>();

if (builder.Configuration.GetValue("Jobs:Enabled", true))
{
    builder.Services.AddEpochJobs();
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer()
    .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(
        ApiKeyAuthenticationHandler.SchemeName, _ => { });

builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<RsaKeyProvider, IOptions<JwtOptions>>((options, keys, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = keys.SecurityKey,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.TryGetValue(AuthCookies.AccessCookie, out var token))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();
var disableIpLimits = builder.Configuration.GetValue("RateLimiting:DisableIpLimits", false);
builder.Services.AddRateLimiter(options => RateLimiterConfig.Configure(options, disableIpLimits));

var frontendOrigin = builder.Configuration["FrontendOrigin"]
    ?? builder.Configuration["FRONTEND_ORIGIN"]
    ?? "http://localhost:3000";

builder.Services.AddCors(options =>
    options.AddPolicy("frontend", policy => policy
        .WithOrigins(frontendOrigin)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));

var app = builder.Build();

if (app.Configuration.GetValue("RunMigrations", true))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EpochDbContext>();
    db.Database.Migrate();
}

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors("frontend");
app.UseMiddleware<ResendEmailExtractionMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapHeartbeatEndpoints();
app.MapDashboardEndpoints();
app.MapSettingsEndpoints();
app.MapExportEndpoints();
app.MapImportEndpoints();
app.MapAccountEndpoints();

app.MapGet("/health", () => Results.Ok(new { status = "ok" })).WithTags("Health");

app.Run();

public partial class Program;
