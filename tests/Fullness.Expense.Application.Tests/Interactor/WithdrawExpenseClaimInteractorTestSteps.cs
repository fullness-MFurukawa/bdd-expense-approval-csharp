using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;
using Reqnroll;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// WithdrawExpenseClaimInteractor の結合テストのステップ定義
/// （features/application/interactor/WithdrawExpenseClaimInteractor.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ユースケースの呼び出しと、結果の検証だけを行う。
/// 取り下げの前に、登録されている経費申請を読み直して記録する。
/// </remarks>
[Binding]
public class WithdrawExpenseClaimInteractorTestSteps(
    InteractorScenarioContext context, InteractorTestConfiguration configuration)
{
    /// <summary>申請者でない社員（登録されている社員）</summary>
    private static readonly EmployeeId NonApplicantId = InteractorCommonSteps.SupervisorId;

    // ── もし ──

    [When("申請者が経費申請を取り下げる")]
    public void ApplicantWithdraws() => Withdraw(context.ClaimId!, InteractorCommonSteps.ApplicantId);

    [When("申請者でない社員が経費申請を取り下げる")]
    public void NonApplicantWithdraws() => Withdraw(context.ClaimId!, NonApplicantId);

    [When("登録されていない社員が経費申請を取り下げる")]
    public void UnregisteredEmployeeWithdraws() => Withdraw(context.ClaimId!, InteractorCommonSteps.UnregisteredEmployeeId);

    [When("申請者が登録されていない経費申請を取り下げる")]
    public void WithdrawsUnregisteredClaim() => Withdraw(ExpenseClaimId.Generate(), InteractorCommonSteps.ApplicantId);

    // ── ならば ──

    [Then("取り下げは受け付けられる")]
    public void WithdrawalIsAccepted()
    {
        Assert.IsNull(context.OperationNotAllowed);
        Assert.IsNull(context.ClaimNotFound);
    }

    [Then("取り下げは受け付けられない")]
    public void WithdrawalIsNotAllowed() => Assert.IsNotNull(context.OperationNotAllowed);

    private void Withdraw(ExpenseClaimId claimId, EmployeeId operatorId)
    {
        context.ClaimBefore = configuration.FindClaim(claimId);
        try
        {
            configuration.Execute<IWithdrawExpenseClaimUseCase>(
                useCase => useCase.Execute(new WithdrawExpenseClaimCommand(claimId.Value, operatorId.Value)));
        }
        catch (OperationNotAllowedException e)
        {
            context.OperationNotAllowed = e;
        }
        catch (ExpenseClaimNotFoundException e)
        {
            context.ClaimNotFound = e;
        }
    }
}
