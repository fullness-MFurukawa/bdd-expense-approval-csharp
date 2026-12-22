using Fullness.Expense.Application.Transaction;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Infrastructure.Adapter;
using Fullness.Expense.Infrastructure.Initializer;
using Fullness.Expense.Infrastructure.Repository;
using Fullness.Expense.Infrastructure.Transaction;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Fullness.Expense.Host.Config;

/// <summary>
/// データベースと、インフラストラクチャ層のクラスを、依存性の注入に登録する（infrastructure.md「依存性の注入」）。
/// </summary>
public static class InfrastructureConfiguration
{
    /// <summary>
    /// データベースの接続、ExpenseDbContext、Adapter、リポジトリの実装、トランザクションの管理の実装、サンプルの社員の登録を担当するクラスを登録する。
    /// </summary>
    /// <param name="services">登録先</param>
    /// <returns>登録先</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton(_ => OpenKeepAliveConnection());

        // 保持するための接続を先に開くため、接続文字列は、その接続から取得する
        services.AddDbContext<ExpenseDbContext>((provider, options) =>
            options.UseSqlite(provider.GetRequiredService<SqliteConnection>().ConnectionString));

        services.AddSingleton<ExpenseClaimEntityAdapter>();
        services.AddSingleton<EmployeeEntityAdapter>();
        services.AddScoped<IExpenseClaimRepository, EfExpenseClaimRepository>();
        services.AddScoped<IEmployeeRepository, EfEmployeeRepository>();
        services.AddScoped<ITransactionManager, EfTransactionManager>();
        services.AddScoped<SampleEmployeeLoader>();

        return services;
    }

    /// <summary>
    /// メモリ上のデータベースを保持するための接続を開く。すべての接続を閉じると、データベースは消える（CS-037）。
    /// </summary>
    /// <remarks>
    /// データベースの名前は、依存性の注入の設定を構築するごとに変える。
    /// </remarks>
    private static SqliteConnection OpenKeepAliveConnection()
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = $"expense-{Guid.NewGuid()}",
            Mode = SqliteOpenMode.Memory,
            Cache = SqliteCacheMode.Shared,
        };
        var connection = new SqliteConnection(connectionString.ToString());
        connection.Open();
        return connection;
    }
}
