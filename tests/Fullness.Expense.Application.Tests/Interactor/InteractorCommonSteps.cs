using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Result;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Steps.Common;
using Reqnroll;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// インタラクターの結合テストの共通ステップ。複数の .feature で使用するステップと、前提のステップを定義する。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。前提の準備と、登録されている経費申請の検証だけを行う。
/// 前提のユースケースの実行では例外を捕まえず、前提の失敗としてシナリオを止める。
/// </remarks>
[Binding]
public class InteractorCommonSteps(
    InteractorScenarioContext context, InteractorTestConfiguration configuration, TestClock clock)
{
    /// <summary>申請者</summary>
    internal static readonly EmployeeId ApplicantId = new("E001");

    /// <summary>申請者の上長</summary>
    internal static readonly EmployeeId SupervisorId = new("E002");

    /// <summary>申請者の部門長</summary>
    internal static readonly EmployeeId DepartmentHeadId = new("E003");

    /// <summary>経理部門の担当者</summary>
    internal static readonly EmployeeId AccountingStaffId = new("E004");

    /// <summary>登録されていない社員</summary>
    internal static readonly EmployeeId UnregisteredEmployeeId = new("E999");

    /// <summary>役割ごとの、その役割で操作する社員</summary>
    internal static readonly IReadOnlyDictionary<ApproverRole, EmployeeId> Operators =
        new Dictionary<ApproverRole, EmployeeId>
        {
            [ApproverRole.Supervisor] = SupervisorId,
            [ApproverRole.DepartmentHead] = DepartmentHeadId,
            [ApproverRole.Accounting] = AccountingStaffId,
        };

    /// <summary>シナリオに記述のない金額に与える値</summary>
    internal static readonly Money DefaultAmount = new(3_000);

    /// <summary>シナリオに記述のない種別に与える値</summary>
    internal const ExpenseType DefaultType = ExpenseType.Transportation;

    /// <summary>シナリオに記述のない摘要に与える値</summary>
    internal const string DefaultDescription = "業務のための経費";

    /// <summary>シナリオに記述のない領収書の有無に与える値</summary>
    internal const bool DefaultReceiptAttached = true;

    // ── 前提 ──

    [Given("今日は {日付} である")]
    public void TodayIs(DateOnly today) => clock.SetToday(today);

    [Given("申請者と、申請者の上長、部門長、経理部門の担当者が登録されている")]
    public void EmployeesAreRegistered() =>
        configuration.Execute<IEmployeeRepository>(repository =>
        {
            repository.Save(new Employee(ApplicantId, SupervisorId, DepartmentHeadId, false));
            repository.Save(new Employee(SupervisorId, null, null, false));
            repository.Save(new Employee(DepartmentHeadId, null, null, false));
            repository.Save(new Employee(AccountingStaffId, null, null, true));
        });

    [Given("申請者が {金額} の {種別} を申請した")]
    public void ApplicantSubmitted(Money amount, ExpenseType type) =>
        Submit(new ClaimContent(
            type.ToString(), amount.Value, clock.Today, DefaultDescription, DefaultReceiptAttached));

    /// <summary>
    /// 時計をその日に設定して申請し、時計を元の今日に戻す。
    /// </summary>
    [Given("申請者が {日付} に、発生日 {日付} で申請した")]
    public void ApplicantSubmittedOn(DateOnly submittedOn, DateOnly incurredOn)
    {
        var today = clock.Today;
        clock.SetToday(submittedOn);
        Submit(new ClaimContent(
            DefaultType.ToString(), DefaultAmount.Value, incurredOn, DefaultDescription, DefaultReceiptAttached));
        clock.SetToday(today);
    }

    [Given("申請者が次の内容で申請した:")]
    public void ApplicantSubmittedWithContent(DataTable table)
    {
        var items = StepValueConverter.ToItems(table);
        Submit(new ClaimContent(
            StepValueConverter.ToExpenseType(items["種別"]).ToString(),
            StepValueConverter.ToMoney(items["金額"]).Value,
            StepValueConverter.ToDate(items["発生日"]),
            items["摘要"],
            StepValueConverter.ToReceiptAttached(items["領収書"])));
    }

    [Given("{役割}が経費申請を承認した")]
    public void ApproverApproved(ApproverRole role) =>
        configuration.Execute<IApproveExpenseClaimUseCase>(
            useCase => useCase.Execute(new ApproveExpenseClaimCommand(context.ClaimId!.Value, Operators[role].Value)));

    [Given("{役割}が経費申請を差し戻した")]
    public void ApproverSentBack(ApproverRole role) =>
        configuration.Execute<ISendBackExpenseClaimUseCase>(
            useCase => useCase.Execute(new SendBackExpenseClaimCommand(context.ClaimId!.Value, Operators[role].Value)));

    // ── ならば ──

    [Then("その操作は受け付けられない")]
    public void OperationIsNotAllowed() => Assert.IsNotNull(context.OperationNotAllowed);

    [Then("登録されている経費申請は{役割}の承認待ちである")]
    public void RegisteredClaimIsPendingApprovalBy(ApproverRole role)
    {
        var claim = RegisteredClaim();
        Assert.AreEqual(ClaimStatus.PendingApproval, claim.Status);
        Assert.AreEqual(role, claim.NextApprover());
    }

    [Then("登録されている経費申請は承認済みである")]
    public void RegisteredClaimIsApproved() => Assert.AreEqual(ClaimStatus.Approved, RegisteredClaim().Status);

    [Then("登録されている経費申請は差戻しである")]
    public void RegisteredClaimIsReturned() => Assert.AreEqual(ClaimStatus.Returned, RegisteredClaim().Status);

    [Then("登録されている経費申請は取下げ済みである")]
    public void RegisteredClaimIsWithdrawn() => Assert.AreEqual(ClaimStatus.Withdrawn, RegisteredClaim().Status);

    [Then("登録されている経費申請は精算済みである")]
    public void RegisteredClaimIsSettled() => Assert.AreEqual(ClaimStatus.Settled, RegisteredClaim().Status);

    /// <summary>
    /// 操作の前の承認の記録に、その役割を加えたものと一致することを確かめる。
    /// </summary>
    [Then("登録されている経費申請の承認の記録に、{役割}の承認が加わる")]
    public void ApprovalIsRecordedFor(ApproverRole role)
    {
        List<ApproverRole> expected = [.. context.ClaimBefore!.ApprovedRoles, role];
        CollectionAssert.AreEqual(expected, RegisteredClaim().ApprovedRoles.ToList());
    }

    /// <summary>
    /// 操作の前に読み直した経費申請と、すべての項目が同じであることを確かめる。
    /// </summary>
    [Then("登録されている経費申請は変わらない")]
    public void RegisteredClaimIsUnchanged()
    {
        var before = context.ClaimBefore!;
        var after = RegisteredClaim();
        Assert.AreEqual(before.Id, after.Id);
        Assert.AreEqual(before.ApplicantId, after.ApplicantId);
        Assert.AreEqual(before.Type, after.Type);
        Assert.AreEqual(before.Amount, after.Amount);
        Assert.AreEqual(before.IncurredOn, after.IncurredOn);
        Assert.AreEqual(before.Description, after.Description);
        Assert.AreEqual(before.ReceiptAttached, after.ReceiptAttached);
        Assert.AreEqual(before.Status, after.Status);
        Assert.AreEqual(before.ApprovalRoute, after.ApprovalRoute);
        CollectionAssert.AreEqual(before.ApprovedRoles.ToList(), after.ApprovedRoles.ToList());
    }

    [Then("経費申請が存在しないことが通知される")]
    public void ClaimNotFoundIsNotified() => Assert.IsNotNull(context.ClaimNotFound);

    [Then("登録されている経費申請の承認ルートは {承認ルート} である")]
    public void RegisteredClaimApprovalRouteIs(ApprovalRoute approvalRoute) =>
        Assert.AreEqual(approvalRoute, RegisteredClaim().ApprovalRoute);

    /// <summary>申請者として申請し、登録された経費申請の識別子を記録する。</summary>
    private void Submit(ClaimContent content)
    {
        var result = configuration.Execute<ISubmitExpenseClaimUseCase, ExpenseClaimResult>(
            useCase => useCase.Execute(new SubmitExpenseClaimCommand(ApplicantId.Value, content)));
        context.ClaimId = new ExpenseClaimId(result.Id);
    }

    private ExpenseClaim RegisteredClaim()
    {
        Assert.IsNotNull(context.ClaimId);
        var claim = configuration.FindClaim(context.ClaimId);
        Assert.IsNotNull(claim);
        return claim;
    }
}
