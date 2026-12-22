using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;
using Reqnroll;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// SendBackExpenseClaimInteractor の結合テストのステップ定義
/// （features/application/interactor/SendBackExpenseClaimInteractor.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ユースケースの呼び出しと、結果の検証だけを行う。
/// 差戻しの前に、登録されている経費申請を読み直して記録する。
/// </remarks>
[Binding]
public class SendBackExpenseClaimInteractorTestSteps(
    InteractorScenarioContext context, InteractorTestConfiguration configuration)
{
    // ── もし ──

    [When("{役割}が経費申請を差し戻す")]
    public void ApproverSendsBack(ApproverRole role) => SendBack(context.ClaimId!, InteractorCommonSteps.Operators[role]);

    [When("申請者が経費申請を差し戻す")]
    public void ApplicantSendsBack() => SendBack(context.ClaimId!, InteractorCommonSteps.ApplicantId);

    [When("登録されていない社員が経費申請を差し戻す")]
    public void UnregisteredEmployeeSendsBack() => SendBack(context.ClaimId!, InteractorCommonSteps.UnregisteredEmployeeId);

    [When("上長が登録されていない経費申請を差し戻す")]
    public void SendsBackUnregisteredClaim() => SendBack(ExpenseClaimId.Generate(), InteractorCommonSteps.SupervisorId);

    // ── ならば ──

    [Then("差戻しは受け付けられる")]
    public void SendBackIsAccepted()
    {
        Assert.IsNull(context.OperationNotAllowed);
        Assert.IsNull(context.ClaimNotFound);
    }

    [Then("差戻しは受け付けられない")]
    public void SendBackIsNotAllowed() => Assert.IsNotNull(context.OperationNotAllowed);

    private void SendBack(ExpenseClaimId claimId, EmployeeId operatorId)
    {
        context.ClaimBefore = configuration.FindClaim(claimId);
        try
        {
            configuration.Execute<ISendBackExpenseClaimUseCase>(
                useCase => useCase.Execute(new SendBackExpenseClaimCommand(claimId.Value, operatorId.Value)));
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
