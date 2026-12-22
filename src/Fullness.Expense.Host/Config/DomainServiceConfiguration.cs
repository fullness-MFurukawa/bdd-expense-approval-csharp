using System.Reflection;
using Fullness.Expense.Domain.Service;

namespace Fullness.Expense.Host.Config;

/// <summary>
/// <see cref="DomainServiceAttribute"/> が付いたドメインサービスを、依存性の注入に登録する（CS-023）。
/// </summary>
public static class DomainServiceConfiguration
{
    /// <summary>
    /// ドメイン層のドメインサービスを、クラスの型で登録する。
    /// </summary>
    /// <param name="services">登録先</param>
    /// <returns>登録先</returns>
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        var domainServices = typeof(DomainServiceAttribute).Assembly.GetTypes()
            .Where(type => type.GetCustomAttribute<DomainServiceAttribute>() is not null);
        foreach (var domainService in domainServices)
        {
            services.AddSingleton(domainService);
        }

        return services;
    }
}
