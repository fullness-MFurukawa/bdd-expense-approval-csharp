namespace Fullness.Expense.Shared.Adapter;

/// <summary>
/// 変換元を変換先に変換する（architecture.md「層に属さない共通のプロジェクト（Shared）」、CS-005）。
/// </summary>
/// <remarks>
/// 各層の Adapter の名前空間のクラスが実装する。
/// </remarks>
/// <typeparam name="S">変換元</typeparam>
/// <typeparam name="T">変換先</typeparam>
public interface IAdapter<S, T>
{
    /// <summary>
    /// 変換元を変換先に変換する。
    /// </summary>
    /// <param name="source">変換元</param>
    /// <returns>変換先</returns>
    T Convert(S source);
}
