using FluentValidation;
using MediatR;
using TemplateDotNetProject.Features.Common.Behaviors;

namespace TemplateDotNetProject.Features.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddCommonFeatures(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
