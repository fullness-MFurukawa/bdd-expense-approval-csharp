namespace Fullness.Expense.Domain.Factory;

/// <summary>
/// 組み立ての元になる値から、集約を組み立てる（domain.md「経費申請の識別子と復元」、CS-006）。
/// </summary>
/// <remarks>
/// 集約を組み立てるだけとし、検証などの業務の判断は行わない。
/// </remarks>
/// <typeparam name="S">組み立ての元になる値</typeparam>
/// <typeparam name="T">組み立てる集約</typeparam>
public interface IFactory<S, T>
{
    /// <summary>
    /// 組み立ての元になる値から、集約を組み立てる。
    /// </summary>
    /// <param name="source">組み立ての元になる値</param>
    /// <returns>組み立てた集約</returns>
    T Create(S source);
}
