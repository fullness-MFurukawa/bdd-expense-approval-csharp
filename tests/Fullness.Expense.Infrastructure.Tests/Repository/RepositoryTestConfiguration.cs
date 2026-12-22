using Fullness.Expense.Host.Config;
using Microsoft.Extensions.DependencyInjection;

namespace Fullness.Expense.Infrastructure.Repository;

/// <summary>
/// リポジトリの実装の結合テストで、依存性の注入とメモリ上の SQLite を構築する（CS-040）。
/// </summary>
/// <remarks>
/// Reqnroll が、シナリオごとに新しく作り、ステップ定義のクラスのコンストラクタに注入する。
/// 登録には、本番と同じ Host.Config を使用する。データベースは、シナリオごとに別のものになる（CS-037）。
/// </remarks>
public sealed class RepositoryTestConfiguration : IDisposable
{
    private readonly ServiceProvider _provider;

    public RepositoryTestConfiguration()
    {
        _provider = new ServiceCollection()
            .AddDomainFactories()
            .AddInfrastructure()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        Execute<ExpenseDbContext>(context => context.Database.EnsureCreated());
    }

    /// <summary>
    /// 登録されたクラスの処理を、新しいスコープで実行する。
    /// </summary>
    /// <remarks>
    /// 呼び出すごとに ExpenseDbContext と接続が別になるため、取得は、データベースから読み直した内容を返す。
    /// </remarks>
    /// <typeparam name="T">処理を実行するクラスの、登録された型</typeparam>
    /// <typeparam name="TResult">処理の結果の型</typeparam>
    /// <param name="operation">処理</param>
    /// <returns>処理の結果</returns>
    public TResult Execute<T, TResult>(Func<T, TResult> operation)
        where T : notnull
    {
        using var scope = _provider.CreateScope();
        return operation(scope.ServiceProvider.GetRequiredService<T>());
    }

    /// <summary>
    /// 登録されたクラスの、結果を返さない処理を、新しいスコープで実行する。
    /// </summary>
    /// <typeparam name="T">処理を実行するクラスの、登録された型</typeparam>
    /// <param name="operation">処理</param>
    public void Execute<T>(Action<T> operation)
        where T : notnull
    {
        using var scope = _provider.CreateScope();
        operation(scope.ServiceProvider.GetRequiredService<T>());
    }

    /// <summary>接続を閉じ、メモリ上のデータベースを破棄する。</summary>
    public void Dispose() => _provider.Dispose();
}
