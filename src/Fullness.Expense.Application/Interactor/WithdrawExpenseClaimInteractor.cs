using Fullness.Expense.Application.Adapter;
using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Result;
using Fullness.Expense.Application.Transaction;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// 経費申請を取り下げるユースケースの実装（REQ-6、application.md「2. ユースケースの実行」）。
/// </summary>
/// <param name="transactionManager">トランザクションの管理</param>
/// <param name="expenseClaimFinder">経費申請を取得する共通の部品</param>
/// <param name="operatorFinder">操作する社員を取得する共通の部品</param>
/// <param name="expenseClaimRepository">経費申請のリポジトリ</param>
/// <param name="resultAdapter">経費申請を、ユースケースの結果に変換する Adapter</param>
public class WithdrawExpenseClaimInteractor(
    ITransactionManager transactionManager,
    ExpenseClaimFinder expenseClaimFinder,
    OperatorFinder operatorFinder,
    IExpenseClaimRepository expenseClaimRepository,
    ExpenseClaimResultAdapter resultAdapter)
    : IWithdrawExpenseClaimUseCase
{
    /// <inheritdoc/>
    public ExpenseClaimResult Execute(WithdrawExpenseClaimCommand command) =>
        transactionManager.Execute(() =>
        {
            var operatorId = new EmployeeId(command.OperatorId);
            var claim = expenseClaimFinder.Find(new ExpenseClaimId(command.ClaimId));
            operatorFinder.Find(operatorId);
            claim.Withdraw(operatorId);
            expenseClaimRepository.Save(claim);
            return resultAdapter.Convert(claim);
        });
}
