namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 経費申請の状態。
/// </summary>
public enum ClaimStatus
{
    /// <summary>承認待ち</summary>
    PendingApproval,

    /// <summary>差戻し</summary>
    Returned,

    /// <summary>承認済み</summary>
    Approved,

    /// <summary>精算済み</summary>
    Settled,

    /// <summary>取下げ済み</summary>
    Withdrawn,
}
