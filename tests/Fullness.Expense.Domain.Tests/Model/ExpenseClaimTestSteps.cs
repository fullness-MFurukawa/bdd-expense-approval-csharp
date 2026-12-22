using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Service;
using Fullness.Expense.Steps.Common;
using Fullness.Expense.Steps.Unit;
using Reqnroll;

namespace Fullness.Expense.Domain.Model;

/// <summary>
/// ExpenseClaim の単体テストのステップ定義（features/domain/model/ExpenseClaim.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ExpenseClaim の呼び出しと、結果の検証だけを行う。
/// 申請の検証と承認ルートの決定は、ExpenseClaim が担当しないため、テストダブルに替える（CS-024）。
/// 申請と再申請の後の承認ルートは UnitScenarioContext に設定し、共通ステップ（Steps.Unit）で検証する。
/// 前提の経費申請は、Factory（ExpenseClaimFactory）で、状態、承認ルート、承認の記録を指定して作成する。
/// </remarks>
[Binding]
public class ExpenseClaimTestSteps(UnitScenarioContext context)
{
    /// <summary>申請者</summary>
    private static readonly EmployeeId ApplicantId = new("applicant");

    /// <summary>申請者でない社員</summary>
    private static readonly EmployeeId OtherEmployeeId = new("other-employee");

    /// <summary>前提で作成する経費申請の既定の金額</summary>
    private static readonly Money DefaultAmount = new(20_000);

    /// <summary>前提で作成する経費申請の既定の種別</summary>
    private const ExpenseType DefaultType = ExpenseType.Transportation;

    /// <summary>「状態が 〜 の経費申請がある」で作成する経費申請の承認ルート</summary>
    private static readonly ApprovalRoute DefaultApprovalRoute =
        new([ApproverRole.Supervisor, ApproverRole.DepartmentHead]);

    /// <summary>シナリオに記述のない発生日に与える値</summary>
    private static readonly DateOnly IncurredOn = new(2027, 9, 10);

    /// <summary>シナリオに記述のない申請日に与える値</summary>
    private static readonly DateOnly SubmittedOn = new(2027, 9, 15);

    /// <summary>シナリオに記述のない摘要に与える値</summary>
    private const string Description = "業務のための経費";

    /// <summary>シナリオに記述のない領収書の有無に与える値</summary>
    private const bool ReceiptAttached = true;

    /// <summary>前提の経費申請を組み立てる Factory</summary>
    private readonly ExpenseClaimFactory _factory = new();

    /// <summary>申請の検証のテストダブル</summary>
    private readonly SubmissionPolicyStub _submissionPolicy = new();

    /// <summary>承認ルートの決定のテストダブル</summary>
    private readonly ApprovalRoutePolicyStub _approvalRoutePolicy = new();

    /// <summary>経費申請</summary>
    private ExpenseClaim _claim = null!;

    /// <summary>操作を受け付けなかった場合の例外</summary>
    private OperationNotAllowedException? _operationNotAllowed;

    // ── 前提 ──

    [Given("承認ルートが {承認ルート} の経費申請がある")]
    public void ClaimWithApprovalRouteExists(ApprovalRoute approvalRoute)
    {
        _claim = CreateClaim(ClaimStatus.PendingApproval, approvalRoute, []);
    }

    [Given("状態が {状態} の経費申請がある")]
    public void ClaimWithStatusExists(ClaimStatus status)
    {
        _claim = CreateClaim(status, DefaultApprovalRoute, ApprovedRolesConsistentWith(status));
    }

    [Given("承認の記録は {承認の記録} である")]
    public void ApprovedRolesAre(IReadOnlyList<ApproverRole> approvedRoles)
    {
        _claim = _factory.Create(SnapshotOf(_claim) with { ApprovedRoles = approvedRoles });
    }

    [Given("経費申請の状態は {状態} である")]
    public void ClaimStatusIs(ClaimStatus status)
    {
        _claim = _factory.Create(SnapshotOf(_claim) with { Status = status });
    }

    [Given("経費申請の内容は {金額} の {種別} である")]
    public void ClaimContentIs(Money amount, ExpenseType type)
    {
        _claim = _factory.Create(SnapshotOf(_claim) with { Amount = amount, Type = type });
    }

    [Given("経費申請の内容は、次のとおりである:")]
    public void ClaimContentIsAsFollows(DataTable table)
    {
        var items = StepValueConverter.ToItems(table);
        _claim = _factory.Create(SnapshotOf(_claim) with
        {
            Type = StepValueConverter.ToExpenseType(items["種別"]),
            Amount = StepValueConverter.ToMoney(items["金額"]),
            IncurredOn = StepValueConverter.ToDate(items["発生日"]),
            Description = items["摘要"],
            ReceiptAttached = StepValueConverter.ToReceiptAttached(items["領収書"]),
        });
    }

    [Given("承認ルートの決定の結果は {承認ルート} である")]
    public void DecidedApprovalRouteIs(ApprovalRoute approvalRoute)
    {
        _approvalRoutePolicy.DecidedApprovalRoute = approvalRoute;
    }

    [Given("申請の検証は{受け付けない理由}ため受け付けない")]
    public void SubmissionPolicyRejectsBecause(RejectionReason reason)
    {
        _submissionPolicy.RejectionReason = reason;
    }

    /// <summary>
    /// 申請者として再申請する。前提の操作のため、受け付けられなかった場合はテストを失敗させる。
    /// </summary>
    [Given("申請者が {金額} の {種別} で再申請した")]
    public void ApplicantResubmitted(Money amount, ExpenseType type)
    {
        _claim.Resubmit(
            ApplicantId, type, amount, IncurredOn, Description, ReceiptAttached, SubmittedOn,
            _submissionPolicy, _approvalRoutePolicy);
    }

    /// <summary>
    /// 差し戻す。前提の操作のため、受け付けられなかった場合はテストを失敗させる。
    /// </summary>
    [Given("{役割}が経費申請を差し戻した")]
    public void ApproverSentBack(ApproverRole role)
    {
        _claim.SendBack(role);
    }

    // ── もし ──

    [When("申請者が {金額} の {種別} を申請する")]
    public void ApplicantSubmits(Money amount, ExpenseType type)
    {
        Submit(type, amount, IncurredOn, Description, ReceiptAttached);
    }

    [When("申請者が次の内容で申請する:")]
    public void ApplicantSubmitsWithContent(DataTable table)
    {
        var items = StepValueConverter.ToItems(table);
        Submit(
            StepValueConverter.ToExpenseType(items["種別"]),
            StepValueConverter.ToMoney(items["金額"]),
            StepValueConverter.ToDate(items["発生日"]),
            items["摘要"],
            StepValueConverter.ToReceiptAttached(items["領収書"]));
    }

    [When("{役割}が経費申請を承認する")]
    public void ApproverApproves(ApproverRole role)
    {
        Perform(() => _claim.Approve(role));
    }

    [When("{役割}が経費申請を差し戻す")]
    public void ApproverSendsBack(ApproverRole role)
    {
        Perform(() => _claim.SendBack(role));
    }

    [When("申請者が {金額} の {種別} で再申請する")]
    public void ApplicantResubmits(Money amount, ExpenseType type)
    {
        Resubmit(ApplicantId, type, amount, IncurredOn, Description, ReceiptAttached);
    }

    [When("申請者が次の内容で再申請する:")]
    public void ApplicantResubmitsWithContent(DataTable table)
    {
        var items = StepValueConverter.ToItems(table);
        Resubmit(
            ApplicantId,
            StepValueConverter.ToExpenseType(items["種別"]),
            StepValueConverter.ToMoney(items["金額"]),
            StepValueConverter.ToDate(items["発生日"]),
            items["摘要"],
            StepValueConverter.ToReceiptAttached(items["領収書"]));
    }

    [When("申請者でない社員が {金額} の {種別} で再申請する")]
    public void NonApplicantResubmits(Money amount, ExpenseType type)
    {
        Resubmit(OtherEmployeeId, type, amount, IncurredOn, Description, ReceiptAttached);
    }

    [When("申請者が経費申請を取り下げる")]
    public void ApplicantWithdraws()
    {
        Perform(() => _claim.Withdraw(ApplicantId));
    }

    [When("申請者でない社員が経費申請を取り下げる")]
    public void NonApplicantWithdraws()
    {
        Perform(() => _claim.Withdraw(OtherEmployeeId));
    }

    [When("{役割}が経費申請を精算する")]
    public void ApproverSettles(ApproverRole role)
    {
        Perform(() => _claim.Settle(role));
    }

    // ── ならば ──

    [Then("経費申請は{役割}の承認待ちになる")]
    public void ClaimIsPendingApprovalBy(ApproverRole role)
    {
        AssertPendingApprovalBy(role);
    }

    [Then("経費申請は{役割}の承認待ちのままである")]
    public void ClaimRemainsPendingApprovalBy(ApproverRole role)
    {
        AssertPendingApprovalBy(role);
    }

    [Then("経費申請は{状態}になる")]
    public void ClaimBecomes(ClaimStatus status)
    {
        Assert.AreEqual(status, _claim.Status);
    }

    [Then("経費申請は{状態}のままである")]
    public void ClaimRemains(ClaimStatus status)
    {
        Assert.AreEqual(status, _claim.Status);
    }

    [Then("承認の記録は {承認の記録} になる")]
    public void ApprovedRolesBecome(IReadOnlyList<ApproverRole> approvedRoles)
    {
        Assert.AreSequenceEqual(approvedRoles, _claim.ApprovedRoles);
    }

    [Then("承認の記録は {承認の記録} のままである")]
    public void ApprovedRolesRemain(IReadOnlyList<ApproverRole> approvedRoles)
    {
        Assert.AreSequenceEqual(approvedRoles, _claim.ApprovedRoles);
    }

    [Then("経費申請の内容は {金額} の {種別} になる")]
    public void ClaimContentBecomes(Money amount, ExpenseType type)
    {
        AssertContent(amount, type);
    }

    [Then("経費申請の内容は {金額} の {種別} のままである")]
    public void ClaimContentRemains(Money amount, ExpenseType type)
    {
        AssertContent(amount, type);
    }

    [Then("経費申請の内容は、次のとおりになる:")]
    public void ClaimContentBecomesAsFollows(DataTable table)
    {
        var items = StepValueConverter.ToItems(table);
        Assert.AreEqual(StepValueConverter.ToExpenseType(items["種別"]), _claim.Type);
        Assert.AreEqual(StepValueConverter.ToMoney(items["金額"]), _claim.Amount);
        Assert.AreEqual(StepValueConverter.ToDate(items["発生日"]), _claim.IncurredOn);
        Assert.AreEqual(items["摘要"], _claim.Description);
        Assert.AreEqual(StepValueConverter.ToReceiptAttached(items["領収書"]), _claim.ReceiptAttached);
    }

    [Then("承認は受け付けられない")]
    public void ApprovalIsNotAllowed()
    {
        Assert.IsNotNull(_operationNotAllowed);
    }

    [Then("差戻しは受け付けられない")]
    public void SendBackIsNotAllowed()
    {
        Assert.IsNotNull(_operationNotAllowed);
    }

    [Then("再申請は受け付けられない")]
    public void ResubmissionIsNotAllowed()
    {
        Assert.IsNotNull(_operationNotAllowed);
    }

    [Then("取り下げは受け付けられない")]
    public void WithdrawalIsNotAllowed()
    {
        Assert.IsNotNull(_operationNotAllowed);
    }

    [Then("精算は受け付けられない")]
    public void SettlementIsNotAllowed()
    {
        Assert.IsNotNull(_operationNotAllowed);
    }

    [Then("再申請は{受け付けない理由}ため受け付けられない")]
    public void ResubmissionIsRejectedBecause(RejectionReason reason)
    {
        Assert.IsNotNull(context.ClaimRejected);
        Assert.AreEqual(reason, context.ClaimRejected.Reason);
    }

    // ── 補助 ──

    /// <summary>既定の内容の経費申請を、状態、承認ルート、承認の記録を指定して作成する。</summary>
    private ExpenseClaim CreateClaim(
        ClaimStatus status, ApprovalRoute approvalRoute, IReadOnlyList<ApproverRole> approvedRoles) =>
        _factory.Create(new ExpenseClaimSnapshot(
            ExpenseClaimId.Generate(), ApplicantId, DefaultType, DefaultAmount, IncurredOn, Description,
            ReceiptAttached, status, approvalRoute, approvedRoles));

    /// <summary>経費申請の現在の値を、組み立ての元になる値として取り出す。</summary>
    private static ExpenseClaimSnapshot SnapshotOf(ExpenseClaim claim) =>
        new(claim.Id, claim.ApplicantId, claim.Type, claim.Amount, claim.IncurredOn, claim.Description,
            claim.ReceiptAttached, claim.Status, claim.ApprovalRoute, claim.ApprovedRoles);

    /// <summary>
    /// 状態と整合する承認の記録を返す。承認済みと精算済みでは承認ルートのすべての役割、それ以外では、なし。
    /// </summary>
    private static IReadOnlyList<ApproverRole> ApprovedRolesConsistentWith(ClaimStatus status) =>
        status is ClaimStatus.Approved or ClaimStatus.Settled ? DefaultApprovalRoute.Roles : [];

    private void Submit(
        ExpenseType type, Money amount, DateOnly incurredOn, string description, bool receiptAttached)
    {
        try
        {
            _claim = ExpenseClaim.Submit(
                ApplicantId, type, amount, incurredOn, description, receiptAttached, SubmittedOn,
                _submissionPolicy, _approvalRoutePolicy);
            context.ApprovalRoute = _claim.ApprovalRoute;
        }
        catch (ClaimRejectedException e)
        {
            context.ClaimRejected = e;
        }
    }

    private void Resubmit(
        EmployeeId operatorId, ExpenseType type, Money amount, DateOnly incurredOn, string description,
        bool receiptAttached)
    {
        try
        {
            _claim.Resubmit(
                operatorId, type, amount, incurredOn, description, receiptAttached, SubmittedOn,
                _submissionPolicy, _approvalRoutePolicy);
            context.ApprovalRoute = _claim.ApprovalRoute;
        }
        catch (OperationNotAllowedException e)
        {
            _operationNotAllowed = e;
        }
        catch (ClaimRejectedException e)
        {
            context.ClaimRejected = e;
        }
    }

    private void Perform(Action operation)
    {
        try
        {
            operation();
        }
        catch (OperationNotAllowedException e)
        {
            _operationNotAllowed = e;
        }
    }

    private void AssertPendingApprovalBy(ApproverRole role)
    {
        Assert.AreEqual(ClaimStatus.PendingApproval, _claim.Status);
        Assert.AreEqual(role, _claim.NextApprover());
    }

    private void AssertContent(Money amount, ExpenseType type)
    {
        Assert.AreEqual(amount, _claim.Amount);
        Assert.AreEqual(type, _claim.Type);
    }

    /// <summary>申請の検証のテストダブル。前提で与えた理由で受け付けない。</summary>
    private sealed class SubmissionPolicyStub : SubmissionPolicy
    {
        /// <summary>申請の検証が受け付けない理由。null なら申請を受け付ける</summary>
        public RejectionReason? RejectionReason { get; set; }

        public override void Validate(
            Money amount, DateOnly incurredOn, bool receiptAttached, DateOnly submittedOn)
        {
            if (RejectionReason is not null)
            {
                throw new ClaimRejectedException(RejectionReason);
            }
        }
    }

    /// <summary>承認ルートの決定のテストダブル。前提で与えた承認ルートを返す。</summary>
    private sealed class ApprovalRoutePolicyStub : ApprovalRoutePolicy
    {
        /// <summary>承認ルートの決定の結果。null のまま決定を求められた場合は、テストを失敗させる</summary>
        public ApprovalRoute? DecidedApprovalRoute { get; set; }

        public override ApprovalRoute Decide(ExpenseType type, Money amount) =>
            DecidedApprovalRoute
            ?? throw new InvalidOperationException("承認ルートの決定の結果が、前提で与えられていない");
    }
}
