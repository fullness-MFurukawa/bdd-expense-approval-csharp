using Fullness.Expense.Domain.Factory;

namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 経費申請の組み立ての元になる値から、経費申請を組み立てる（domain.md「経費申請の識別子と復元」、CS-025）。
/// </summary>
/// <remarks>
/// 集約を組み立てるだけとし、検証と承認ルートの決定は行わない。保存された状態、承認ルート、承認の記録を、
/// そのまま経費申請に与える。経費申請の復元は、この Factory を通す方法だけとする。
/// </remarks>
[DomainFactory]
public sealed class ExpenseClaimFactory : IFactory<ExpenseClaimSnapshot, ExpenseClaim>
{
    /// <inheritdoc/>
    public ExpenseClaim Create(ExpenseClaimSnapshot source) =>
        new(source.Id, source.ApplicantId, source.Type, source.Amount, source.IncurredOn, source.Description,
            source.ReceiptAttached, source.Status, source.ApprovalRoute, [.. source.ApprovedRoles]);
}
