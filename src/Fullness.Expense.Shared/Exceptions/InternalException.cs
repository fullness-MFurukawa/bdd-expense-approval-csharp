namespace Fullness.Expense.Shared.Exceptions;

/// <summary>
/// システムの内部のエラー。データベースへのアクセスの失敗や、データの不整合を表す（CS-038）。
/// </summary>
/// <remarks>
/// 業務上の失敗とは区別する。メッセージは開発者向けであり、応答には含めない。
/// </remarks>
public class InternalException : Exception
{
    /// <summary>
    /// システムの内部のエラーを作成する。
    /// </summary>
    /// <param name="message">開発者向けのメッセージ</param>
    public InternalException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// 原因の例外を保持する、システムの内部のエラーを作成する。
    /// </summary>
    /// <param name="message">開発者向けのメッセージ</param>
    /// <param name="innerException">原因の例外</param>
    public InternalException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
