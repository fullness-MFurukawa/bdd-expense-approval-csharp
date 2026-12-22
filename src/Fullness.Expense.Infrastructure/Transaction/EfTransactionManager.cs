using Fullness.Expense.Application.Transaction;
using Fullness.Expense.Infrastructure.Repository;

namespace Fullness.Expense.Infrastructure.Transaction;

/// <summary>
/// トランザクションの管理の実装（CS-043）。
/// </summary>
/// <remarks>
/// リポジトリの実装と同じスコープの <see cref="ExpenseDbContext"/> で、トランザクションを開始する。
/// </remarks>
/// <param name="context">トランザクションを開始する DbContext</param>
public class EfTransactionManager(ExpenseDbContext context) : ITransactionManager
{
    /// <inheritdoc/>
    /// <remarks>
    /// コミットせずにトランザクションを破棄すると、変更は取り消される。
    /// </remarks>
    public T Execute<T>(Func<T> operation)
    {
        using var transaction = context.Database.BeginTransaction();
        var result = operation();
        transaction.Commit();
        return result;
    }
}
