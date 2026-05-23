using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Core;

public static class DepedencyInjection
{
    //Extension method to add services related to Core Project to the depedency Injection container
    public static IServiceCollection AddCoreDependency(this IServiceCollection services)
    {
        //To Do: Add Services to Ioc Container

        return services;
    }
}

