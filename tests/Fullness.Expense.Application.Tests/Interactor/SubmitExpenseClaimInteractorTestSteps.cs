using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Result;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Infrastructure.Repository;
using Fullness.Expense.Steps.Common;
using Reqnroll;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// SubmitExpenseClaimInteractor の結合テストのステップ定義
/// （features/application/interactor/SubmitExpenseClaimInteractor.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ユースケースの呼び出しと、結果の検証だけを行う。
/// シナリオに記述のない項目には、申請が受け付けられる値を与える。
/// </remarks>
[Binding]
public class SubmitExpenseClaimInteractorTestSteps(
    InteractorScenarioContext context, InteractorTestConfiguration configuration, TestClock clock)
{
    /// <summary>申請した経費申請の内容</summary>
    private ClaimContent? _submittedContent;

    /// <summary>申請を受け付けなかった場合の例外</summary>
    private ClaimRejectedException? _claimRejected;

    // ── もし ──

    [When("申請者が {金額} の {種別} を申請する")]
    public void ApplicantSubmits(Money amount, ExpenseType type) =>
        Submit(InteractorCommonSteps.ApplicantId, ContentOf(amount, type));

    [When("申請者が 発生日 {日付}、金額 {金額}、領収書 {領収書} で申請する")]
    public void ApplicantSubmitsWithDetails(DateOnly incurredOn, Money amount, bool receiptAttached) =>
        Submit(InteractorCommonSteps.ApplicantId, ContentOf(incurredOn, amount, receiptAttached));

    [When("登録されていない社員が {金額} の {種別} を申請する")]
    public void UnregisteredEmployeeSubmits(Money amount, ExpenseType type) =>
        Submit(InteractorCommonSteps.UnregisteredEmployeeId, ContentOf(amount, type));

    // ── ならば ──

    [Then("申請は受け付けられる")]
    public void SubmissionIsAccepted()
    {
        Assert.IsNull(_claimRejected);
        Assert.IsNull(context.OperationNotAllowed);
        Assert.IsNotNull(context.ClaimId);
    }

    [Then("申請は{受け付けない理由}ため受け付けられない")]
    public void SubmissionIsRejectedBecause(RejectionReason reason)
    {
        Assert.IsNotNull(_claimRejected);
        Assert.AreEqual(reason, _claimRejected.Reason);
    }

    [Then("登録されている経費申請の申請者と内容は、申請したとおりである")]
    public void RegisteredClaimMatchesSubmission()
    {
        var claim = configuration.FindClaim(context.ClaimId!);
        Assert.IsNotNull(claim);
        Assert.IsNotNull(_submittedContent);
        Assert.AreEqual(InteractorCommonSteps.ApplicantId, claim.ApplicantId);
        Assert.AreEqual(_submittedContent.Type, claim.Type.ToString());
        Assert.AreEqual(_submittedContent.Amount, claim.Amount.Value);
        Assert.AreEqual(_submittedContent.IncurredOn, claim.IncurredOn);
        Assert.AreEqual(_submittedContent.Description, claim.Description);
        Assert.AreEqual(_submittedContent.ReceiptAttached, claim.ReceiptAttached);
    }

    [Then("経費申請は登録されない")]
    public void ClaimIsNotRegistered() =>
        Assert.AreEqual(0, configuration.Execute<ExpenseDbContext, int>(db => db.ExpenseClaims.Count()));

    /// <summary>金額と種別のほかの項目に、受け付けられる値を与える。</summary>
    private ClaimContent ContentOf(Money amount, ExpenseType type) =>
        new(type.ToString(), amount.Value, clock.Today, InteractorCommonSteps.DefaultDescription,
            InteractorCommonSteps.DefaultReceiptAttached);

    /// <summary>発生日、金額、領収書の有無のほかの項目に、受け付けられる値を与える。</summary>
    private static ClaimContent ContentOf(DateOnly incurredOn, Money amount, bool receiptAttached) =>
        new(InteractorCommonSteps.DefaultType.ToString(), amount.Value, incurredOn,
            InteractorCommonSteps.DefaultDescription, receiptAttached);

    private void Submit(EmployeeId operatorId, ClaimContent content)
    {
        _submittedContent = content;
        try
        {
            var result = configuration.Execute<ISubmitExpenseClaimUseCase, ExpenseClaimResult>(
                useCase => useCase.Execute(new SubmitExpenseClaimCommand(operatorId.Value, content)));
            context.ClaimId = new ExpenseClaimId(result.Id);
        }
        catch (ClaimRejectedException e)
        {
            _claimRejected = e;
        }
        catch (OperationNotAllowedException e)
        {
            context.OperationNotAllowed = e;
        }
    }
}
