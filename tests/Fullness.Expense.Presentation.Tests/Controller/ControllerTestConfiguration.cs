using Fullness.Expense.Infrastructure.Repository;
using Fullness.Expense.Steps.Common;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Fullness.Expense.Presentation.Controller;

/// <summary>
/// コントローラの結合テストで、アプリケーションの全体を起動する（CS-061）。
/// </summary>
/// <remarks>
/// Reqnroll が、シナリオごとに新しく作り、ステップ定義のクラスのコンストラクタに注入する。
/// 本番と同じ Program.cs を実行し、時計だけを <see cref="TestClock"/> に替える。
/// データベースは、シナリオごとに別のものになる（CS-037）。
/// 起動の際に登録されるサンプルの社員が、前提のステップの誤りを隠さないように、表を空にする。
/// </remarks>
public sealed class ControllerTestConfiguration : IDisposable
{
    private readonly WebApplicationFactory<Program> _root = new();
    private readonly WebApplicationFactory<Program> _factory;

    public ControllerTestConfiguration(TestClock clock)
    {
        _factory = _root.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(clock)));
        Client = _factory.CreateClient();
        Execute<ExpenseDbContext>(context =>
        {
            context.ExpenseClaims.ExecuteDelete();
            context.Employees.ExecuteDelete();
        });
    }

    /// <summary>申請 API に要求を送信するクライアント</summary>
    public HttpClient Client { get; }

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
        using var scope = _factory.Services.CreateScope();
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
        using var scope = _factory.Services.CreateScope();
        operation(scope.ServiceProvider.GetRequiredService<T>());
    }

    /// <summary>アプリケーションを終了し、メモリ上のデータベースを破棄する。</summary>
    public void Dispose()
    {
        Client.Dispose();
        _factory.Dispose();
        _root.Dispose();
    }
}
