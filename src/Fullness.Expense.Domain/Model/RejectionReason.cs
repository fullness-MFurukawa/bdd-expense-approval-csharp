namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 受け付けない理由。申請の検証で受け付けない理由と、通知する文面を保持する。
/// </summary>
/// <remarks>
/// 値は、このクラスで定義する4つだけとする（CS-021）。
/// 文面は、要件定義の受け入れ基準（REQ-1-E1 から REQ-1-E4）と一字一句一致させる。
/// </remarks>
public sealed class RejectionReason
{
    /// <summary>金額が下限に満たない（REQ-1-E1）</summary>
    public static readonly RejectionReason AmountBelowMinimum =
        new(nameof(AmountBelowMinimum), "金額は1円以上で入力してください。");

    /// <summary>発生日が未来の日付である（REQ-1-E4）</summary>
    public static readonly RejectionReason IncurredDateInFuture =
        new(nameof(IncurredDateInFuture), "発生日に未来の日付は指定できません。");

    /// <summary>申請期限を過ぎている（REQ-1-E3）</summary>
    public static readonly RejectionReason DeadlinePassed =
        new(nameof(DeadlinePassed), "発生日から30日を過ぎた経費は申請できません。");

    /// <summary>領収書が添付されていない（REQ-1-E2）</summary>
    public static readonly RejectionReason ReceiptRequired =
        new(nameof(ReceiptRequired), "5,000円を超える経費の申請には、領収書の添付が必要です。");

    private RejectionReason(string name, string message)
    {
        Name = name;
        Message = message;
    }

    /// <summary>受け付けない理由の名前</summary>
    public string Name { get; }

    /// <summary>通知する文面</summary>
    public string Message { get; }
}
