using System.Reflection;
using Fullness.Expense.Domain.Factory;

namespace Fullness.Expense.Host.Config;

/// <summary>
/// <see cref="DomainFactoryAttribute"/> が付いた Factory の実装を、依存性の注入に登録する（CS-023）。
/// </summary>
public static class DomainFactoryConfiguration
{
    /// <summary>
    /// ドメイン層の Factory の実装を、<see cref="IFactory{S, T}"/> の型で登録する。
    /// </summary>
    /// <param name="services">登録先</param>
    /// <returns>登録先</returns>
    public static IServiceCollection AddDomainFactories(this IServiceCollection services)
    {
        var implementations = typeof(DomainFactoryAttribute).Assembly.GetTypes()
            .Where(type => type.GetCustomAttribute<DomainFactoryAttribute>() is not null);

        foreach (var implementation in implementations)
        {
            var factories = implementation.GetInterfaces()
                .Where(type => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IFactory<,>));

            foreach (var factory in factories)
            {
                services.AddSingleton(factory, implementation);
            }
        }

        return services;
    }
}
