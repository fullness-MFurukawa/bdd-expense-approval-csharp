using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;
using Reqnroll;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// SettleExpenseClaimInteractor の結合テストのステップ定義
/// （features/application/interactor/SettleExpenseClaimInteractor.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ユースケースの呼び出しと、結果の検証だけを行う。
/// 精算の前に、登録されている経費申請を読み直して記録する。
/// </remarks>
[Binding]
public class SettleExpenseClaimInteractorTestSteps(
    InteractorScenarioContext context, InteractorTestConfiguration configuration)
{
    // ── もし ──

    [When("{役割}が経費申請を精算する")]
    public void ApproverSettles(ApproverRole role) => Settle(context.ClaimId!, InteractorCommonSteps.Operators[role]);

    [When("申請者が経費申請を精算する")]
    public void ApplicantSettles() => Settle(context.ClaimId!, InteractorCommonSteps.ApplicantId);

    [When("登録されていない社員が経費申請を精算する")]
    public void UnregisteredEmployeeSettles() => Settle(context.ClaimId!, InteractorCommonSteps.UnregisteredEmployeeId);

    [When("経理が登録されていない経費申請を精算する")]
    public void SettlesUnregisteredClaim() => Settle(ExpenseClaimId.Generate(), InteractorCommonSteps.AccountingStaffId);

    // ── ならば ──

    [Then("精算は受け付けられる")]
    public void SettlementIsAccepted()
    {
        Assert.IsNull(context.OperationNotAllowed);
        Assert.IsNull(context.ClaimNotFound);
    }

    [Then("精算は受け付けられない")]
    public void SettlementIsNotAllowed() => Assert.IsNotNull(context.OperationNotAllowed);

    private void Settle(ExpenseClaimId claimId, EmployeeId operatorId)
    {
        context.ClaimBefore = configuration.FindClaim(claimId);
        try
        {
            configuration.Execute<ISettleExpenseClaimUseCase>(
                useCase => useCase.Execute(new SettleExpenseClaimCommand(claimId.Value, operatorId.Value)));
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
