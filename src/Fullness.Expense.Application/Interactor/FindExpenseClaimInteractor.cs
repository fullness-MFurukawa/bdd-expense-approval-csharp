using Fullness.Expense.Application.Adapter;
using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Result;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// 経費申請を参照するユースケースの実装（REQ-5、application.md「2. ユースケースの実行」）。
/// </summary>
/// <remarks>
/// 取得だけを行うため、トランザクションを使用しない（CS-044）。
/// </remarks>
/// <param name="expenseClaimFinder">経費申請を取得する共通の部品</param>
/// <param name="resultAdapter">経費申請を、ユースケースの結果に変換する Adapter</param>
public class FindExpenseClaimInteractor(ExpenseClaimFinder expenseClaimFinder, ExpenseClaimResultAdapter resultAdapter)
    : IFindExpenseClaimUseCase
{
    /// <inheritdoc/>
    public ExpenseClaimResult Execute(FindExpenseClaimCommand command) =>
        resultAdapter.Convert(expenseClaimFinder.Find(new ExpenseClaimId(command.ClaimId)));
}
