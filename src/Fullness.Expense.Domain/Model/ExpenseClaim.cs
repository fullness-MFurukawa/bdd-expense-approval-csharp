using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Service;

namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 経費申請。申請の内容、状態、承認ルート、承認の記録を保持する集約ルート。
/// </summary>
public sealed class ExpenseClaim
{
    private readonly List<ApproverRole> _approvedRoles;

    /// <summary>
    /// 経費申請を組み立てる。申請する処理と、復元（<see cref="ExpenseClaimFactory"/>）だけが使用する（CS-006）。
    /// 検証と承認ルートの決定は行わない。
    /// </summary>
    internal ExpenseClaim(
        ExpenseClaimId id,
        EmployeeId applicantId,
        ExpenseType type,
        Money amount,
        DateOnly incurredOn,
        string description,
        bool receiptAttached,
        ClaimStatus status,
        ApprovalRoute approvalRoute,
        List<ApproverRole> approvedRoles)
    {
        Id = id;
        ApplicantId = applicantId;
        Type = type;
        Amount = amount;
        IncurredOn = incurredOn;
        Description = description;
        ReceiptAttached = receiptAttached;
        Status = status;
        ApprovalRoute = approvalRoute;
        _approvedRoles = approvedRoles;
    }

    /// <summary>経費申請の識別子</summary>
    public ExpenseClaimId Id { get; }

    /// <summary>申請者</summary>
    public EmployeeId ApplicantId { get; }

    /// <summary>種別</summary>
    public ExpenseType Type { get; private set; }

    /// <summary>金額</summary>
    public Money Amount { get; private set; }

    /// <summary>発生日</summary>
    public DateOnly IncurredOn { get; private set; }

    /// <summary>摘要</summary>
    public string Description { get; private set; }

    /// <summary>領収書の有無</summary>
    public bool ReceiptAttached { get; private set; }

    /// <summary>状態</summary>
    public ClaimStatus Status { get; private set; }

    /// <summary>承認ルート</summary>
    public ApprovalRoute ApprovalRoute { get; private set; }

    /// <summary>承認の記録（承認した役割を、承認の順序で保持する）。複製を返す</summary>
    public IReadOnlyList<ApproverRole> ApprovedRoles => [.. _approvedRoles];

    /// <summary>
    /// 申請する（REQ-1）。経費申請の識別子は、この処理の中で生成する。
    /// </summary>
    /// <param name="applicantId">申請者</param>
    /// <param name="type">種別</param>
    /// <param name="amount">金額</param>
    /// <param name="incurredOn">発生日</param>
    /// <param name="description">摘要</param>
    /// <param name="receiptAttached">領収書の有無</param>
    /// <param name="submittedOn">申請日</param>
    /// <param name="submissionPolicy">申請の検証</param>
    /// <param name="approvalRoutePolicy">承認ルートの決定</param>
    /// <returns>承認待ちの経費申請</returns>
    /// <exception cref="ClaimRejectedException">
    /// 申請の内容が検証で受け付けられない場合（REQ-1-E1 から REQ-1-E4）
    /// </exception>
    public static ExpenseClaim Submit(
        EmployeeId applicantId,
        ExpenseType type,
        Money amount,
        DateOnly incurredOn,
        string description,
        bool receiptAttached,
        DateOnly submittedOn,
        SubmissionPolicy submissionPolicy,
        ApprovalRoutePolicy approvalRoutePolicy)
    {
        submissionPolicy.Validate(amount, incurredOn, receiptAttached, submittedOn);
        var approvalRoute = approvalRoutePolicy.Decide(type, amount);
        return new ExpenseClaim(
            ExpenseClaimId.Generate(), applicantId, type, amount, incurredOn, description,
            receiptAttached, ClaimStatus.PendingApproval, approvalRoute, []);
    }

    /// <summary>
    /// 承認する（REQ-2）。
    /// </summary>
    /// <param name="approverRole">操作する承認者の役割</param>
    /// <exception cref="OperationNotAllowedException">
    /// 承認待ちの状態でない場合（REQ-2-E2）、または操作する承認者が次の承認者でない場合（REQ-2-E1）
    /// </exception>
    public void Approve(ApproverRole approverRole)
    {
        if (Status != ClaimStatus.PendingApproval)
        {
            throw new OperationNotAllowedException();
        }

        if (NextApprover() != approverRole)
        {
            throw new OperationNotAllowedException();
        }

        _approvedRoles.Add(approverRole);
        if (NextApprover() is null)
        {
            Status = ClaimStatus.Approved;
        }
    }

    /// <summary>
    /// 差し戻す（REQ-3）。
    /// </summary>
    /// <param name="approverRole">操作する承認者の役割</param>
    /// <exception cref="OperationNotAllowedException">
    /// 承認待ちの状態でない場合（REQ-3-E2）、または操作する承認者が次の承認者でない場合（REQ-3-E1）
    /// </exception>
    public void SendBack(ApproverRole approverRole)
    {
        if (Status != ClaimStatus.PendingApproval)
        {
            throw new OperationNotAllowedException();
        }

        if (NextApprover() != approverRole)
        {
            throw new OperationNotAllowedException();
        }

        Status = ClaimStatus.Returned;
    }

    /// <summary>
    /// 修正して再申請する（REQ-4）。
    /// </summary>
    /// <remarks>
    /// 修正後の内容を検証し、修正後の金額と種別から承認ルートを決定し直す。
    /// それまでの承認を取り消し、承認待ちの状態にする。
    /// </remarks>
    /// <param name="operatorId">操作する社員</param>
    /// <param name="type">修正後の種別</param>
    /// <param name="amount">修正後の金額</param>
    /// <param name="incurredOn">修正後の発生日</param>
    /// <param name="description">修正後の摘要</param>
    /// <param name="receiptAttached">修正後の領収書の有無</param>
    /// <param name="resubmittedOn">再申請の日。申請期限と未来の日付の判定の基準とする</param>
    /// <param name="submissionPolicy">申請の検証</param>
    /// <param name="approvalRoutePolicy">承認ルートの決定</param>
    /// <exception cref="OperationNotAllowedException">
    /// 差戻しの状態でない場合（REQ-4-E1）、または操作する社員が申請者でない場合（REQ-4-E2）
    /// </exception>
    /// <exception cref="ClaimRejectedException">
    /// 修正後の内容が検証で受け付けられない場合（REQ-4-E3）
    /// </exception>
    public void Resubmit(
        EmployeeId operatorId,
        ExpenseType type,
        Money amount,
        DateOnly incurredOn,
        string description,
        bool receiptAttached,
        DateOnly resubmittedOn,
        SubmissionPolicy submissionPolicy,
        ApprovalRoutePolicy approvalRoutePolicy)
    {
        if (Status != ClaimStatus.Returned)
        {
            throw new OperationNotAllowedException();
        }

        if (ApplicantId != operatorId)
        {
            throw new OperationNotAllowedException();
        }

        submissionPolicy.Validate(amount, incurredOn, receiptAttached, resubmittedOn);
        Type = type;
        Amount = amount;
        IncurredOn = incurredOn;
        Description = description;
        ReceiptAttached = receiptAttached;
        ApprovalRoute = approvalRoutePolicy.Decide(type, amount);
        _approvedRoles.Clear();
        Status = ClaimStatus.PendingApproval;
    }

    /// <summary>
    /// 取り下げる（REQ-6）。
    /// </summary>
    /// <param name="operatorId">操作する社員</param>
    /// <exception cref="OperationNotAllowedException">
    /// 承認待ちまたは差戻しの状態でない場合（REQ-6-E1）、または操作する社員が申請者でない場合（REQ-6-E2）
    /// </exception>
    public void Withdraw(EmployeeId operatorId)
    {
        if (Status != ClaimStatus.PendingApproval && Status != ClaimStatus.Returned)
        {
            throw new OperationNotAllowedException();
        }

        if (ApplicantId != operatorId)
        {
            throw new OperationNotAllowedException();
        }

        Status = ClaimStatus.Withdrawn;
    }

    /// <summary>
    /// 精算する（REQ-7）。
    /// </summary>
    /// <param name="approverRole">操作する承認者の役割</param>
    /// <exception cref="OperationNotAllowedException">
    /// 承認済みの状態でない場合（REQ-7-E1）、または操作する承認者の役割が経理でない場合（REQ-7-E2）
    /// </exception>
    public void Settle(ApproverRole approverRole)
    {
        if (Status != ClaimStatus.Approved)
        {
            throw new OperationNotAllowedException();
        }

        if (approverRole != ApproverRole.Accounting)
        {
            throw new OperationNotAllowedException();
        }

        Status = ClaimStatus.Settled;
    }

    /// <summary>
    /// 次の承認者（REQ-2、REQ-5）。
    /// </summary>
    /// <returns>次の承認者の役割。次の承認者がいない場合は null</returns>
    public ApproverRole? NextApprover() => ApprovalRoute.NextApprover(_approvedRoles);
}
