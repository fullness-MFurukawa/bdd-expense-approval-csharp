namespace Fullness.Expense.Shared.Adapter;

/// <summary>
/// 変換元と変換先を相互に変換する（architecture.md「層に属さない共通のプロジェクト（Shared）」、CS-005）。
/// </summary>
/// <remarks>
/// <see cref="IAdapter{S, T}"/> の変換に、変換先から変換元を復元する処理を加える。
/// </remarks>
/// <typeparam name="S">変換元</typeparam>
/// <typeparam name="T">変換先</typeparam>
public interface IBidirectionalAdapter<S, T> : IAdapter<S, T>
{
    /// <summary>
    /// 変換先から変換元を復元する。
    /// </summary>
    /// <param name="target">変換先</param>
    /// <returns>復元した変換元</returns>
    S Restore(T target);
}
