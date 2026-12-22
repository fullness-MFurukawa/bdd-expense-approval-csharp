using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Application.Result;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Steps.Common;
using Reqnroll;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// FindExpenseClaimInteractor の結合テストのステップ定義
/// （features/application/interactor/FindExpenseClaimInteractor.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ユースケースの呼び出しと、結果の検証だけを行う。
/// 参照の前に、登録されている経費申請を読み直して記録する。
/// </remarks>
[Binding]
public class FindExpenseClaimInteractorTestSteps(
    InteractorScenarioContext context, InteractorTestConfiguration configuration)
{
    /// <summary>参照した経費申請</summary>
    private ExpenseClaimResult? _found;

    // ── もし ──

    [When("経費申請を参照する")]
    public void FindsClaim() => Find(context.ClaimId!);

    [When("登録されていない経費申請を参照する")]
    public void FindsUnregisteredClaim() => Find(ExpenseClaimId.Generate());

    // ── ならば ──

    /// <summary>
    /// 識別子を除くすべての項目を照合する。表の「申請者」は、前提で申請した申請者を表す。
    /// </summary>
    [Then("参照した経費申請は、次の内容である:")]
    public void FoundClaimIs(DataTable table)
    {
        var items = StepValueConverter.ToItems(table);
        Assert.IsNotNull(_found);
        Assert.AreEqual("申請者", items["申請者"]);
        Assert.AreEqual(InteractorCommonSteps.ApplicantId.Value, _found.ApplicantId);
        Assert.AreEqual(StepValueConverter.ToExpenseType(items["種別"]).ToString(), _found.Type);
        Assert.AreEqual(StepValueConverter.ToMoney(items["金額"]).Value, _found.Amount);
        Assert.AreEqual(StepValueConverter.ToDate(items["発生日"]), _found.IncurredOn);
        Assert.AreEqual(items["摘要"], _found.Description);
        Assert.AreEqual(StepValueConverter.ToReceiptAttached(items["領収書"]), _found.ReceiptAttached);
        Assert.AreEqual(StepValueConverter.ToClaimStatus(items["状態"]).ToString(), _found.Status);
        CollectionAssert.AreEqual(
            StepValueConverter.ToApprovalRoute(items["承認ルート"]).Roles.Select(role => role.ToString()).ToList(),
            _found.ApprovalRoute.ToList());
        Assert.AreEqual(StepValueConverter.ToApproverRole(items["次の承認者"]).ToString(), _found.NextApprover);
    }

    [Then("参照した経費申請の識別子は、申請した経費申請の識別子である")]
    public void FoundClaimIdIsSubmittedId()
    {
        Assert.IsNotNull(_found);
        Assert.AreEqual(context.ClaimId!.Value, _found.Id);
    }

    private void Find(ExpenseClaimId claimId)
    {
        context.ClaimBefore = configuration.FindClaim(claimId);
        try
        {
            _found = configuration.Execute<IFindExpenseClaimUseCase, ExpenseClaimResult>(
                useCase => useCase.Execute(new FindExpenseClaimCommand(claimId.Value)));
        }
        catch (ExpenseClaimNotFoundException e)
        {
            context.ClaimNotFound = e;
        }
    }
}
