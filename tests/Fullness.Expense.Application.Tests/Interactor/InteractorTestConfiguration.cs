using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Host.Config;
using Fullness.Expense.Infrastructure.Repository;
using Fullness.Expense.Steps.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// インタラクターの結合テストで、依存性の注入とメモリ上の SQLite を構築する（CS-052）。
/// </summary>
/// <remarks>
/// Reqnroll が、シナリオごとに新しく作り、ステップ定義のクラスのコンストラクタに注入する。
/// 登録には、本番と同じ Host.Config を使用し、時計だけを <see cref="TestClock"/> に替える。
/// データベースは、シナリオごとに別のものになる（CS-037）。
/// </remarks>
public sealed class InteractorTestConfiguration : IDisposable
{
    private readonly ServiceProvider _provider;

    public InteractorTestConfiguration(TestClock clock)
    {
        _provider = new ServiceCollection()
            .AddDomainFactories()
            .AddDomainServices()
            .AddInfrastructure()
            .AddApplication()
            .AddSingleton<TimeProvider>(clock)
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        Execute<ExpenseDbContext>(context => context.Database.EnsureCreated());
    }

    /// <summary>
    /// 登録されたクラスの処理を、新しいスコープで実行する。
    /// </summary>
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
    /// 登録されたクラスの、結果を使用しない処理を、新しいスコープで実行する。
    /// </summary>
    /// <typeparam name="T">処理を実行するクラスの、登録された型</typeparam>
    /// <param name="operation">処理</param>
    public void Execute<T>(Action<T> operation)
        where T : notnull
    {
        using var scope = _provider.CreateScope();
        operation(scope.ServiceProvider.GetRequiredService<T>());
    }

    /// <summary>
    /// 登録されている経費申請を、新しいスコープで、リポジトリから読み直す。
    /// </summary>
    /// <param name="id">経費申請の識別子</param>
    /// <returns>経費申請。登録されていない場合は null</returns>
    public ExpenseClaim? FindClaim(ExpenseClaimId id) =>
        Execute<IExpenseClaimRepository, ExpenseClaim?>(repository => repository.FindById(id));

    /// <summary>接続を閉じ、メモリ上のデータベースを破棄する。</summary>
    public void Dispose() => _provider.Dispose();
}
