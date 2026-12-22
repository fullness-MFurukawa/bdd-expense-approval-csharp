using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Domain.Exceptions;

/// <summary>
/// 申請を受け付けない。申請または再申請の内容が、検証で受け付けられない。
/// </summary>
/// <remarks>
/// 通知する文面は、<see cref="Exception.Message"/> で取得する。
/// </remarks>
/// <param name="reason">受け付けない理由</param>
public class ClaimRejectedException(RejectionReason reason) : Exception(reason.Message)
{
    /// <summary>受け付けない理由</summary>
    public RejectionReason Reason { get; } = reason;

    /// <summary>受け付けない理由の名前（ReceiptRequired など）</summary>
    /// <remarks>
    /// プレゼンテーション層が、受け付けない理由（<see cref="RejectionReason"/>）を参照せずに、
    /// 失敗の応答に理由の名前を含めるために使用する。申請 API の形への変換は、プレゼンテーション層が行う（CS-022）。
    /// </remarks>
    public string ReasonName => Reason.Name;
}
