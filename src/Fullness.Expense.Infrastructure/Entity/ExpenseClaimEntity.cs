using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Infrastructure.Entity;

/// <summary>
/// 経費申請を保存する Entity Framework Core 用のクラス。
/// </summary>
/// <remarks>
/// 値の保持だけを担当する。経費申請との変換は、Infrastructure.Adapter の ExpenseClaimEntityAdapter が行う。
/// </remarks>
public class ExpenseClaimEntity
{
    private readonly List<ApproverRoleEntity> _approvalRoute = [];
    private readonly List<ApproverRoleEntity> _approvedRoles = [];

    /// <summary>
    /// すべての項目を受け取る。Adapter が使用する。
    /// </summary>
    public ExpenseClaimEntity(
        Guid id,
        string applicantId,
        ExpenseType type,
        long amount,
        DateOnly incurredOn,
        string description,
        bool receiptAttached,
        ClaimStatus status,
        IEnumerable<ApproverRoleEntity> approvalRoute,
        IEnumerable<ApproverRoleEntity> approvedRoles)
        : this(id, applicantId, type, amount, incurredOn, description, receiptAttached, status)
    {
        _approvalRoute = [.. approvalRoute];
        _approvedRoles = [.. approvedRoles];
    }

    /// <summary>
    /// Entity Framework Core が、取得した値から組み立てる際に使用する。
    /// 承認ルートと承認の記録は、コンストラクタでは受け取れないため、組み立てた後に加えられる。
    /// </summary>
    private ExpenseClaimEntity(
        Guid id,
        string applicantId,
        ExpenseType type,
        long amount,
        DateOnly incurredOn,
        string description,
        bool receiptAttached,
        ClaimStatus status)
    {
        Id = id;
        ApplicantId = applicantId;
        Type = type;
        Amount = amount;
        IncurredOn = incurredOn;
        Description = description;
        ReceiptAttached = receiptAttached;
        Status = status;
    }

    /// <summary>経費申請の識別子</summary>
    public Guid Id { get; private set; }

    /// <summary>申請者である社員の識別子</summary>
    public string ApplicantId { get; private set; }

    /// <summary>種別</summary>
    public ExpenseType Type { get; private set; }

    /// <summary>金額（円）</summary>
    public long Amount { get; private set; }

    /// <summary>発生日</summary>
    public DateOnly IncurredOn { get; private set; }

    /// <summary>摘要</summary>
    public string Description { get; private set; }

    /// <summary>領収書の有無</summary>
    public bool ReceiptAttached { get; private set; }

    /// <summary>状態</summary>
    public ClaimStatus Status { get; private set; }

    /// <summary>承認ルート。並びの順序は保証されないため、OrderIndex で並べて使用する</summary>
    public IReadOnlyList<ApproverRoleEntity> ApprovalRoute => _approvalRoute;

    /// <summary>承認の記録。並びの順序は保証されないため、OrderIndex で並べて使用する</summary>
    public IReadOnlyList<ApproverRoleEntity> ApprovedRoles => _approvedRoles;
}
