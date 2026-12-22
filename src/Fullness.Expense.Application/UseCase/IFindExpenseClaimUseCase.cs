using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Application.Result;

namespace Fullness.Expense.Application.UseCase;

/// <summary>
/// 経費申請を参照するユースケース（REQ-5）。
/// </summary>
/// <remarks>
/// 実装は、Application.Interactor の FindExpenseClaimInteractor が行う。
/// </remarks>
public interface IFindExpenseClaimUseCase
{
    /// <summary>
    /// 参照する（REQ-5）。
    /// </summary>
    /// <param name="command">入力</param>
    /// <returns>経費申請</returns>
    /// <exception cref="ExpenseClaimNotFoundException">経費申請が存在しない場合</exception>
    ExpenseClaimResult Execute(FindExpenseClaimCommand command);
}
