namespace Fullness.Expense.Application.Transaction;

/// <summary>
/// トランザクションの管理。実装はインフラストラクチャ層に置く（application.md「トランザクション」、CS-043）。
/// </summary>
public interface ITransactionManager
{
    /// <summary>
    /// 処理を、1つのトランザクションの中で実行する。
    /// </summary>
    /// <remarks>
    /// 処理が正常に終わった場合は、コミットする。例外を送出した場合は、変更を取り消し、例外をそのまま送出する。
    /// </remarks>
    /// <typeparam name="T">処理の結果の型</typeparam>
    /// <param name="operation">処理</param>
    /// <returns>処理の結果</returns>
    T Execute<T>(Func<T> operation);
}
