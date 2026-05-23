using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;

public static class DepedencyInjection
{
    //Extension method to add infrastructure services to the depedency Injection container
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        //To Do: Add Services to Ioc Container

        return services;
    }
}

