using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;
using Reqnroll;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// ApproveExpenseClaimInteractor の結合テストのステップ定義
/// （features/application/interactor/ApproveExpenseClaimInteractor.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ユースケースの呼び出しと、結果の検証だけを行う。
/// 承認の前に、登録されている経費申請を読み直して記録する。
/// </remarks>
[Binding]
public class ApproveExpenseClaimInteractorTestSteps(
    InteractorScenarioContext context, InteractorTestConfiguration configuration)
{
    // ── もし ──

    [When("{役割}が経費申請を承認する")]
    public void ApproverApproves(ApproverRole role) => Approve(context.ClaimId!, InteractorCommonSteps.Operators[role]);

    [When("申請者が経費申請を承認する")]
    public void ApplicantApproves() => Approve(context.ClaimId!, InteractorCommonSteps.ApplicantId);

    [When("登録されていない社員が経費申請を承認する")]
    public void UnregisteredEmployeeApproves() => Approve(context.ClaimId!, InteractorCommonSteps.UnregisteredEmployeeId);

    [When("上長が登録されていない経費申請を承認する")]
    public void ApprovesUnregisteredClaim() => Approve(ExpenseClaimId.Generate(), InteractorCommonSteps.SupervisorId);

    // ── ならば ──

    [Then("承認は受け付けられる")]
    public void ApprovalIsAccepted()
    {
        Assert.IsNull(context.OperationNotAllowed);
        Assert.IsNull(context.ClaimNotFound);
    }

    [Then("承認は受け付けられない")]
    public void ApprovalIsNotAllowed() => Assert.IsNotNull(context.OperationNotAllowed);

    private void Approve(ExpenseClaimId claimId, EmployeeId operatorId)
    {
        context.ClaimBefore = configuration.FindClaim(claimId);
        try
        {
            configuration.Execute<IApproveExpenseClaimUseCase>(
                useCase => useCase.Execute(new ApproveExpenseClaimCommand(claimId.Value, operatorId.Value)));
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
