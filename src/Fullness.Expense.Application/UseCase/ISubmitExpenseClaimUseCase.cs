using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Result;
using Fullness.Expense.Domain.Exceptions;

namespace Fullness.Expense.Application.UseCase;

/// <summary>
/// 経費を申請するユースケース（REQ-1）。
/// </summary>
/// <remarks>
/// 実装は、Application.Interactor の SubmitExpenseClaimInteractor が行う。
/// </remarks>
public interface ISubmitExpenseClaimUseCase
{
    /// <summary>
    /// 申請する（REQ-1）。
    /// </summary>
    /// <param name="command">入力</param>
    /// <returns>処理の後の経費申請</returns>
    /// <exception cref="OperationNotAllowedException">申請者が社員として登録されていない場合</exception>
    /// <exception cref="ClaimRejectedException">申請を受け付けない場合</exception>
    ExpenseClaimResult Execute(SubmitExpenseClaimCommand command);
}
