namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 経費申請の識別子。
/// </summary>
/// <param name="Value">識別子</param>
public sealed record ExpenseClaimId(Guid Value)
{
    /// <summary>
    /// 新しい経費申請の識別子を生成する。
    /// </summary>
    /// <returns>新しい経費申請の識別子</returns>
    public static ExpenseClaimId Generate() => new(Guid.NewGuid());
}
