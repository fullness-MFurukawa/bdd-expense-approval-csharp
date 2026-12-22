namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 承認ルート。承認者の役割を、承認の順序で保持する。
/// </summary>
/// <param name="Roles">承認者の役割（承認の順序）</param>
public sealed record ApprovalRoute(IReadOnlyList<ApproverRole> Roles)
{
    /// <summary>
    /// 次の承認者を求める（REQ-2）。
    /// </summary>
    /// <param name="approvedRoles">承認の記録（承認した役割を、承認の順序で保持する）</param>
    /// <returns>次の承認者の役割。承認ルートのすべての役割が承認した場合は null</returns>
    public ApproverRole? NextApprover(IReadOnlyList<ApproverRole> approvedRoles)
    {
        if (approvedRoles.Count >= Roles.Count)
        {
            return null;
        }

        return Roles[approvedRoles.Count];
    }

    /// <summary>
    /// 役割の並びを、順序を含めて比較する。
    /// </summary>
    /// <remarks>
    /// record の既定の等価性は、リストを参照で比較するため、定義し直す（CS-027）。
    /// </remarks>
    public bool Equals(ApprovalRoute? other) =>
        other is not null && Roles.SequenceEqual(other.Roles);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var role in Roles)
        {
            hash.Add(role);
        }

        return hash.ToHashCode();
    }
}
