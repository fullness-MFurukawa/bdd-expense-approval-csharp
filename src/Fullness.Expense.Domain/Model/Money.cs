namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 金額。円単位の整数を保持する。
/// </summary>
/// <remarks>
/// 下限の検証は行わない（申請の検証で扱う。Java 版 D-008）。
/// </remarks>
/// <param name="Value">金額（円）</param>
public sealed record Money(long Value)
{
    /// <summary>
    /// 金額が上回る。
    /// </summary>
    /// <param name="other">比べる金額</param>
    /// <returns>この金額が、比べる金額を上回る場合は true</returns>
    public bool IsGreaterThan(Money other) => Value > other.Value;
}
