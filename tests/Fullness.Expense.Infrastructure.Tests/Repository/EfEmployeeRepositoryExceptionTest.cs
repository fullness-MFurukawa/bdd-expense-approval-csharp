using System.Data.Common;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Shared.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Fullness.Expense.Infrastructure.Repository;

/// <summary>
/// 社員のリポジトリの実装が、データベースへのアクセスの例外を InternalException に変換することを検証する（CS-038）。
/// </summary>
/// <remarks>
/// 失敗は、実物の SQLite で発生させる。反映の失敗は INSERT を中断するトリガーで、取得の失敗は表の削除で発生させる（CS-039）。
/// </remarks>
[TestClass]
public sealed class EfEmployeeRepositoryExceptionTest : IDisposable
{
    private readonly RepositoryTestConfiguration _configuration = new();

    [TestMethod]
    public void SaveConvertsDbUpdateExceptionToInternalException()
    {
        AbortInsert();

        var exception = Assert.ThrowsExactly<InternalException>(Save);

        Assert.IsInstanceOfType<DbUpdateException>(exception.InnerException);
    }

    [TestMethod]
    public void SaveConvertsDbExceptionToInternalException()
    {
        DropTable();

        var exception = Assert.ThrowsExactly<InternalException>(Save);

        Assert.IsInstanceOfType<DbException>(exception.InnerException);
    }

    [TestMethod]
    public void FindByIdConvertsDbExceptionToInternalException()
    {
        DropTable();

        var exception = Assert.ThrowsExactly<InternalException>(FindById);

        Assert.IsInstanceOfType<DbException>(exception.InnerException);
    }

    public void Dispose() => _configuration.Dispose();

    /// <summary>社員の表への INSERT を中断し、反映の失敗を発生させる。</summary>
    private void AbortInsert() =>
        _configuration.Execute<ExpenseDbContext>(context => context.Database.ExecuteSql(
            $"""
            CREATE TRIGGER abort_insert BEFORE INSERT ON employee
            BEGIN
                SELECT RAISE(ABORT, 'INSERT を中断した');
            END
            """));

    /// <summary>社員の表を削除し、取得の失敗を発生させる。</summary>
    private void DropTable() =>
        _configuration.Execute<ExpenseDbContext>(context => context.Database.ExecuteSql($"DROP TABLE employee"));

    private void Save() =>
        _configuration.Execute<IEmployeeRepository>(
            repository => repository.Save(new Employee(new EmployeeId("E001"), null, null, false)));

    private void FindById() =>
        _configuration.Execute<IEmployeeRepository>(repository => repository.FindById(new EmployeeId("E001")));
}
