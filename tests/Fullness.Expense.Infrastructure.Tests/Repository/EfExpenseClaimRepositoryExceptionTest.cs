using System.Data.Common;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Shared.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Fullness.Expense.Infrastructure.Repository;

/// <summary>
/// 経費申請のリポジトリの実装が、データベースへのアクセスの例外を InternalException に変換することを検証する（CS-038）。
/// </summary>
/// <remarks>
/// 失敗は、実物の SQLite で発生させる。反映の失敗は INSERT を中断するトリガーで、取得の失敗は表の削除で発生させる（CS-039）。
/// </remarks>
[TestClass]
public sealed class EfExpenseClaimRepositoryExceptionTest : IDisposable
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

    /// <summary>経費申請の表への INSERT を中断し、反映の失敗を発生させる。</summary>
    private void AbortInsert() =>
        _configuration.Execute<ExpenseDbContext>(context => context.Database.ExecuteSql(
            $"""
            CREATE TRIGGER abort_insert BEFORE INSERT ON expense_claim
            BEGIN
                SELECT RAISE(ABORT, 'INSERT を中断した');
            END
            """));

    /// <summary>経費申請の表を削除し、取得の失敗を発生させる。</summary>
    private void DropTable() =>
        _configuration.Execute<ExpenseDbContext>(context => context.Database.ExecuteSql($"DROP TABLE expense_claim"));

    private void Save() =>
        _configuration.Execute<IExpenseClaimRepository>(repository => repository.Save(Claim()));

    private void FindById() =>
        _configuration.Execute<IExpenseClaimRepository>(repository => repository.FindById(ExpenseClaimId.Generate()));

    private static ExpenseClaim Claim() =>
        new ExpenseClaimFactory().Create(new ExpenseClaimSnapshot(
            ExpenseClaimId.Generate(), new EmployeeId("E001"), ExpenseType.Transportation, new Money(1_000),
            new DateOnly(2027, 9, 15), "交通費", true, ClaimStatus.PendingApproval,
            new ApprovalRoute([ApproverRole.Supervisor]), []));
}
