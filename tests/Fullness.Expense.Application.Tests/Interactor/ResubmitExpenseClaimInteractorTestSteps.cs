using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Steps.Common;
using Reqnroll;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// ResubmitExpenseClaimInteractor の結合テストのステップ定義
/// （features/application/interactor/ResubmitExpenseClaimInteractor.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ユースケースの呼び出しと、結果の検証だけを行う。
/// シナリオに記述のない項目には、再申請が受け付けられる値を与える。
/// 再申請の前に、登録されている経費申請を読み直して記録する。
/// </remarks>
[Binding]
public class ResubmitExpenseClaimInteractorTestSteps(
    InteractorScenarioContext context, InteractorTestConfiguration configuration, TestClock clock)
{
    /// <summary>申請者でない社員（登録されている社員）</summary>
    private static readonly EmployeeId NonApplicantId = InteractorCommonSteps.SupervisorId;

    /// <summary>再申請した経費申請の内容</summary>
    private ClaimContent? _resubmittedContent;

    /// <summary>再申請を受け付けなかった場合の例外</summary>
    private ClaimRejectedException? _claimRejected;

    // ── もし ──

    [When("申請者が {金額} の {種別} で再申請する")]
    public void ApplicantResubmits(Money amount, ExpenseType type) =>
        Resubmit(context.ClaimId!, InteractorCommonSteps.ApplicantId, ContentOf(amount, type));

    [When("申請者が 発生日 {日付}、金額 {金額}、領収書 {領収書} で再申請する")]
    public void ApplicantResubmitsWithDetails(DateOnly incurredOn, Money amount, bool receiptAttached) =>
        Resubmit(context.ClaimId!, InteractorCommonSteps.ApplicantId, ContentOf(incurredOn, amount, receiptAttached));

    [When("申請者が次の内容で再申請する:")]
    public void ApplicantResubmitsWithContent(DataTable table)
    {
        var items = StepValueConverter.ToItems(table);
        Resubmit(context.ClaimId!, InteractorCommonSteps.ApplicantId, new ClaimContent(
            StepValueConverter.ToExpenseType(items["種別"]).ToString(),
            StepValueConverter.ToMoney(items["金額"]).Value,
            StepValueConverter.ToDate(items["発生日"]),
            items["摘要"],
            StepValueConverter.ToReceiptAttached(items["領収書"])));
    }

    [When("申請者でない社員が {金額} の {種別} で再申請する")]
    public void NonApplicantResubmits(Money amount, ExpenseType type) =>
        Resubmit(context.ClaimId!, NonApplicantId, ContentOf(amount, type));

    [When("登録されていない社員が {金額} の {種別} で再申請する")]
    public void UnregisteredEmployeeResubmits(Money amount, ExpenseType type) =>
        Resubmit(context.ClaimId!, InteractorCommonSteps.UnregisteredEmployeeId, ContentOf(amount, type));

    [When("申請者が登録されていない経費申請を再申請する")]
    public void ResubmitsUnregisteredClaim() =>
        Resubmit(ExpenseClaimId.Generate(), InteractorCommonSteps.ApplicantId,
            ContentOf(InteractorCommonSteps.DefaultAmount, InteractorCommonSteps.DefaultType));

    // ── ならば ──

    [Then("再申請は受け付けられる")]
    public void ResubmissionIsAccepted()
    {
        Assert.IsNull(_claimRejected);
        Assert.IsNull(context.OperationNotAllowed);
        Assert.IsNull(context.ClaimNotFound);
    }

    [Then("再申請は受け付けられない")]
    public void ResubmissionIsNotAllowed() => Assert.IsNotNull(context.OperationNotAllowed);

    [Then("再申請は{受け付けない理由}ため受け付けられない")]
    public void ResubmissionIsRejectedBecause(RejectionReason reason)
    {
        Assert.IsNotNull(_claimRejected);
        Assert.AreEqual(reason, _claimRejected.Reason);
    }

    [Then("登録されている経費申請の内容は、再申請したとおりである")]
    public void RegisteredClaimMatchesResubmission()
    {
        var claim = configuration.FindClaim(context.ClaimId!);
        Assert.IsNotNull(claim);
        Assert.IsNotNull(_resubmittedContent);
        Assert.AreEqual(InteractorCommonSteps.ApplicantId, claim.ApplicantId);
        Assert.AreEqual(_resubmittedContent.Type, claim.Type.ToString());
        Assert.AreEqual(_resubmittedContent.Amount, claim.Amount.Value);
        Assert.AreEqual(_resubmittedContent.IncurredOn, claim.IncurredOn);
        Assert.AreEqual(_resubmittedContent.Description, claim.Description);
        Assert.AreEqual(_resubmittedContent.ReceiptAttached, claim.ReceiptAttached);
    }

    [Then("登録されている経費申請の承認の記録はない")]
    public void RegisteredClaimHasNoApprovals()
    {
        var claim = configuration.FindClaim(context.ClaimId!);
        Assert.IsNotNull(claim);
        Assert.IsEmpty(claim.ApprovedRoles);
    }

    /// <summary>金額と種別のほかの項目に、受け付けられる値を与える。</summary>
    private ClaimContent ContentOf(Money amount, ExpenseType type) =>
        new(type.ToString(), amount.Value, clock.Today, InteractorCommonSteps.DefaultDescription,
            InteractorCommonSteps.DefaultReceiptAttached);

    /// <summary>発生日、金額、領収書の有無のほかの項目に、受け付けられる値を与える。</summary>
    private static ClaimContent ContentOf(DateOnly incurredOn, Money amount, bool receiptAttached) =>
        new(InteractorCommonSteps.DefaultType.ToString(), amount.Value, incurredOn,
            InteractorCommonSteps.DefaultDescription, receiptAttached);

    private void Resubmit(ExpenseClaimId claimId, EmployeeId operatorId, ClaimContent content)
    {
        _resubmittedContent = content;
        context.ClaimBefore = configuration.FindClaim(claimId);
        try
        {
            configuration.Execute<IResubmitExpenseClaimUseCase>(
                useCase => useCase.Execute(new ResubmitExpenseClaimCommand(claimId.Value, operatorId.Value, content)));
        }
        catch (OperationNotAllowedException e)
        {
            context.OperationNotAllowed = e;
        }
        catch (ExpenseClaimNotFoundException e)
        {
            context.ClaimNotFound = e;
        }
        catch (ClaimRejectedException e)
        {
            _claimRejected = e;
        }
    }
}
