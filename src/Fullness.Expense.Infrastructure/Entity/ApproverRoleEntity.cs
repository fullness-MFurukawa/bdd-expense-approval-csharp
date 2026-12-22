using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Infrastructure.Entity;

/// <summary>
/// 承認ルートと承認の記録の1件を保存する Entity Framework Core 用のクラス（CS-034）。
/// </summary>
/// <remarks>
/// 値の保持だけを担当する。
/// </remarks>
/// <param name="orderIndex">承認の順序。0 から始まる</param>
/// <param name="role">承認者の役割</param>
public class ApproverRoleEntity(int orderIndex, ApproverRole role)
{
    /// <summary>承認の順序。0 から始まる</summary>
    public int OrderIndex { get; private set; } = orderIndex;

    /// <summary>承認者の役割</summary>
    public ApproverRole Role { get; private set; } = role;
}
