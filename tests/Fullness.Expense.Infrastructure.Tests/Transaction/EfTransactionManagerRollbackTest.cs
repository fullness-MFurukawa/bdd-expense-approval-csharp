using Fullness.Expense.Application.Transaction;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Infrastructure.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Fullness.Expense.Infrastructure.Transaction;

/// <summary>
/// 保存した後に例外が発生した場合に、トランザクションの管理の実装が変更を取り消すことを検証する（CS-045）。
/// </summary>
/// <remarks>
/// 実物の SQLite を使用する。保存と、取り消した後の取得は、別のスコープで実行する。
/// </remarks>
[TestClass]
public sealed class EfTransactionManagerRollbackTest : IDisposable
{
    private readonly RepositoryTestConfiguration _configuration = new();

    [TestMethod]
    public void ExecuteRollsBackSavedChangesWhenOperationThrows()
    {
        var id = new EmployeeId("E001");
        var failure = new InvalidOperationException("保存の後に発生した例外");

        var thrown = Assert.ThrowsExactly<InvalidOperationException>(() => SaveAndThrow(id, failure));

        Assert.AreSame(failure, thrown);
        Assert.IsNull(_configuration.Execute<IEmployeeRepository, Employee?>(repository => repository.FindById(id)));
    }

    public void Dispose() => _configuration.Dispose();

    /// <summary>
    /// 1つのスコープのトランザクションの中で、社員を保存し、例外を送出する。
    /// </summary>
    private void SaveAndThrow(EmployeeId id, Exception failure) =>
        _configuration.Execute<IServiceProvider>(provider =>
        {
            var repository = provider.GetRequiredService<IEmployeeRepository>();
            provider.GetRequiredService<ITransactionManager>().Execute<Employee>(() =>
            {
                repository.Save(new Employee(id, null, null, false));
                throw failure;
            });
        });
}
