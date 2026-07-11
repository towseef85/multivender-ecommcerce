using System.Text;
using Asp.Versioning;
using ECommerce.Api.Endpoints;
using ECommerce.Api.ExceptionHandling;
using ECommerce.Api.Middleware;
using ECommerce.Application;
using ECommerce.Infrastructure;
using ECommerce.Infrastructure.Middleware;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    // --- Layer registrations (each layer owns its own extension — Program.cs stays small) ---
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // Mediator defaults every handler to Singleton — our handlers depend on the Scoped
    // IAppDbContext, so the whole pipeline must be registered Scoped instead.
    builder.Services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);

    // --- API versioning: /api/v1/... ---
    builder.Services
        .AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
        })
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'V";
            options.SubstituteApiVersionInUrl = true;
        });

    // --- Global error handling (RFC 7807 ProblemDetails, never leaks stack traces) ---
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    // --- JWT bearer authentication ---
    var jwtSettings = builder.Configuration.GetSection("Jwt");
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidateAudience = true,
                ValidAudience = jwtSettings["Audience"],
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1),
                // Keep our own claim names ("sub", "email") instead of the legacy XML-namespace mapping,
                // except roles which CurrentUser reads via ClaimTypes.Role.
                NameClaimType = "name",
                RoleClaimType = System.Security.Claims.ClaimTypes.Role,
            };
            options.MapInboundClaims = false;
        });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy(AuthPolicies.PlatformUser, policy =>
            policy.RequireAuthenticatedUser().RequireClaim(AppClaimTypes.UserType, "Platform"));
        options.AddPolicy(AuthPolicies.VendorUser, policy =>
            policy.RequireAuthenticatedUser()
                .RequireClaim(AppClaimTypes.UserType, "Vendor")
                .RequireClaim(AppClaimTypes.VendorId));
    });

    // --- CORS: the admin frontend runs on a different origin (port) than the API in dev ---
    const string AdminCorsPolicy = "Admin";
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(AdminCorsPolicy, policy => policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
    });

    // --- Swagger ---
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
        {
            Title = "ECommerce Marketplace API",
            Version = "v1",
        });
    });

    var app = builder.Build();

    // Applies pending migrations on startup (idempotent — no-op once the schema is current).
    // Convenience for local/dev; a real deployment pipeline would run migrations as an explicit
    // release step instead.
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();

        // Local dev has no onboarding flow yet, so seed one login here instead of a manual SQL step.
        if (app.Environment.IsDevelopment())
        {
            var passwordHasher = scope.ServiceProvider.GetRequiredService<ECommerce.Application.Common.Interfaces.IPasswordHasher>();
            await ECommerce.Api.DevDataSeeder.SeedAsync(db, passwordHasher);
        }
    }

    app.UseExceptionHandler(_ => { });

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "ECommerce Marketplace API v1"));
    }

    app.UseSerilogRequestLogging();

    app.UseHttpsRedirection();

    app.UseStaticFiles();

    app.UseCors(AdminCorsPolicy);

    app.UseAuthentication();
    app.UseAuthorization();

    app.UseMiddleware<VendorResolutionMiddleware>();

    // Path-based platform/vendor separation + vendor status checks on every request.
    app.UseMiddleware<ApiAccessControlMiddleware>();

    app.MapHealthEndpoints();
    app.MapAuthEndpoints();
    app.MapVendorEndpoints();
    app.MapProductEndpoints();
    app.MapCategoryEndpoints();
    app.MapBrandEndpoints();
    app.MapOrderEndpoints();
    app.MapDashboardEndpoints();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "ECommerce.Api terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
