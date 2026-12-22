using Fullness.Expense.Application.Adapter;
using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Result;
using Fullness.Expense.Application.Transaction;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// 経費申請を差し戻すユースケースの実装（REQ-3、application.md「2. ユースケースの実行」）。
/// </summary>
/// <param name="transactionManager">トランザクションの管理</param>
/// <param name="expenseClaimFinder">経費申請を取得する共通の部品</param>
/// <param name="operatorRoleFinder">操作する社員の役割を取得する共通の部品</param>
/// <param name="expenseClaimRepository">経費申請のリポジトリ</param>
/// <param name="resultAdapter">経費申請を、ユースケースの結果に変換する Adapter</param>
public class SendBackExpenseClaimInteractor(
    ITransactionManager transactionManager,
    ExpenseClaimFinder expenseClaimFinder,
    OperatorRoleFinder operatorRoleFinder,
    IExpenseClaimRepository expenseClaimRepository,
    ExpenseClaimResultAdapter resultAdapter)
    : ISendBackExpenseClaimUseCase
{
    /// <inheritdoc/>
    public ExpenseClaimResult Execute(SendBackExpenseClaimCommand command) =>
        transactionManager.Execute(() =>
        {
            var claim = expenseClaimFinder.Find(new ExpenseClaimId(command.ClaimId));
            claim.SendBack(operatorRoleFinder.Find(claim, new EmployeeId(command.OperatorId)));
            expenseClaimRepository.Save(claim);
            return resultAdapter.Convert(claim);
        });
}
