using System.Reflection;
using ECommerce.Application.Common.Behaviors;
using ECommerce.Application.Features.Auth.Services;
using FluentValidation;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers everything owned by the Application layer: FluentValidation validators and mediator
    /// pipeline behaviors. Mediator's own DI registration (<c>AddMediator</c>) is source-generated into
    /// the composition root (ECommerce.Api).
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var applicationAssembly = Assembly.GetExecutingAssembly();

        services.AddValidatorsFromAssembly(applicationAssembly);

        // Scoped, not Singleton: LoggingBehavior depends on the scoped IVendorProvider/ICurrentUser.
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

        services.AddScoped<AuthTokenIssuer>();

        return services;
    }
}
