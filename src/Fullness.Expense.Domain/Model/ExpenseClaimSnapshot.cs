namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 経費申請の組み立ての元になる値。
/// </summary>
/// <remarks>
/// 値を保持するだけとし、検証は行わない。経費申請は、<see cref="ExpenseClaimFactory"/> がこの値から組み立てる。
/// </remarks>
/// <param name="Id">経費申請の識別子</param>
/// <param name="ApplicantId">申請者</param>
/// <param name="Type">種別</param>
/// <param name="Amount">金額</param>
/// <param name="IncurredOn">発生日</param>
/// <param name="Description">摘要</param>
/// <param name="ReceiptAttached">領収書の有無</param>
/// <param name="Status">状態</param>
/// <param name="ApprovalRoute">承認ルート</param>
/// <param name="ApprovedRoles">承認の記録（承認した役割を、承認の順序で保持する）</param>
public sealed record ExpenseClaimSnapshot(
    ExpenseClaimId Id,
    EmployeeId ApplicantId,
    ExpenseType Type,
    Money Amount,
    DateOnly IncurredOn,
    string Description,
    bool ReceiptAttached,
    ClaimStatus Status,
    ApprovalRoute ApprovalRoute,
    IReadOnlyList<ApproverRole> ApprovedRoles);
