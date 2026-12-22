using Fullness.Expense.Application.Adapter;
using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Result;
using Fullness.Expense.Application.Transaction;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Domain.Service;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// 経費申請を修正して再申請するユースケースの実装（REQ-4、application.md「2. ユースケースの実行」）。
/// </summary>
/// <param name="transactionManager">トランザクションの管理</param>
/// <param name="expenseClaimFinder">経費申請を取得する共通の部品</param>
/// <param name="operatorFinder">操作する社員を取得する共通の部品</param>
/// <param name="expenseClaimRepository">経費申請のリポジトリ</param>
/// <param name="submissionPolicy">申請の検証</param>
/// <param name="approvalRoutePolicy">承認ルートの決定</param>
/// <param name="timeProvider">時計。今日の日付を取得する</param>
/// <param name="contentAdapter">経費申請の内容を、ドメイン層の値に変換する Adapter</param>
/// <param name="resultAdapter">経費申請を、ユースケースの結果に変換する Adapter</param>
public class ResubmitExpenseClaimInteractor(
    ITransactionManager transactionManager,
    ExpenseClaimFinder expenseClaimFinder,
    OperatorFinder operatorFinder,
    IExpenseClaimRepository expenseClaimRepository,
    SubmissionPolicy submissionPolicy,
    ApprovalRoutePolicy approvalRoutePolicy,
    TimeProvider timeProvider,
    ClaimContentAdapter contentAdapter,
    ExpenseClaimResultAdapter resultAdapter)
    : IResubmitExpenseClaimUseCase
{
    /// <inheritdoc/>
    public ExpenseClaimResult Execute(ResubmitExpenseClaimCommand command) =>
        transactionManager.Execute(() =>
        {
            var operatorId = new EmployeeId(command.OperatorId);
            var content = contentAdapter.Convert(command.Content);
            var claim = expenseClaimFinder.Find(new ExpenseClaimId(command.ClaimId));
            operatorFinder.Find(operatorId);
            claim.Resubmit(operatorId, content.Type, content.Amount, content.IncurredOn,
                content.Description, content.ReceiptAttached,
                DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime), submissionPolicy, approvalRoutePolicy);
            expenseClaimRepository.Save(claim);
            return resultAdapter.Convert(claim);
        });
}
