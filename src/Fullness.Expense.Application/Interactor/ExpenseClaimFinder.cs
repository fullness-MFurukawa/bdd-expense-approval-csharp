using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// 経費申請を取得する、インタラクターの共通の部品（application.md「経費申請の取得」）。
/// </summary>
/// <param name="expenseClaimRepository">経費申請のリポジトリ</param>
public class ExpenseClaimFinder(IExpenseClaimRepository expenseClaimRepository)
{
    /// <summary>
    /// 経費申請を取得する。
    /// </summary>
    /// <param name="id">経費申請の識別子</param>
    /// <returns>経費申請</returns>
    /// <exception cref="ExpenseClaimNotFoundException">経費申請が存在しない場合</exception>
    public ExpenseClaim Find(ExpenseClaimId id) =>
        expenseClaimRepository.FindById(id) ?? throw new ExpenseClaimNotFoundException(id);
}
