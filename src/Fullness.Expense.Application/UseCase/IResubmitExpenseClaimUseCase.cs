using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Application.Result;
using Fullness.Expense.Domain.Exceptions;

namespace Fullness.Expense.Application.UseCase;

/// <summary>
/// 経費申請を修正して再申請するユースケース（REQ-4）。
/// </summary>
/// <remarks>
/// 実装は、Application.Interactor の ResubmitExpenseClaimInteractor が行う。
/// </remarks>
public interface IResubmitExpenseClaimUseCase
{
    /// <summary>
    /// 修正して再申請する（REQ-4）。
    /// </summary>
    /// <param name="command">入力</param>
    /// <returns>処理の後の経費申請</returns>
    /// <exception cref="ExpenseClaimNotFoundException">経費申請が存在しない場合</exception>
    /// <exception cref="OperationNotAllowedException">操作を受け付けない場合</exception>
    /// <exception cref="ClaimRejectedException">再申請を受け付けない場合</exception>
    ExpenseClaimResult Execute(ResubmitExpenseClaimCommand command);
}
