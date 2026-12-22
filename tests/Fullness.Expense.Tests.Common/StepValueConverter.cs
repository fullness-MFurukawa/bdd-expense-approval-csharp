using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Steps.Common;

/// <summary>
/// ステップ文と表に記述した値を、ドメインの値に変換する。
/// </summary>
/// <remarks>
/// パラメータ型（<see cref="ParameterTypes"/>）と、表の値を変換するステップ定義の両方から使用する。
/// 日本語の名称と値の対応は、対訳表（docs/shared/glossary.md）の「列挙の値」に従う。
/// 形式の誤りと不明な値は、<see cref="ArgumentException"/> とする。
/// </remarks>
public static class StepValueConverter
{
    private static readonly Dictionary<string, RejectionReason> RejectionReasons = new()
    {
        ["金額が下限に満たない"] = RejectionReason.AmountBelowMinimum,
        ["発生日が未来の日付である"] = RejectionReason.IncurredDateInFuture,
        ["申請期限を過ぎている"] = RejectionReason.DeadlinePassed,
        ["領収書が添付されていない"] = RejectionReason.ReceiptRequired,
    };

    /// <summary>受け付けない理由を変換する。</summary>
    public static RejectionReason ToRejectionReason(string value) =>
        Lookup(RejectionReasons, value, "受け付けない理由");

    private static T Lookup<T>(Dictionary<string, T> values, string value, string item) =>
        values.TryGetValue(value, out var converted)
            ? converted
            : throw new ArgumentException($"{item}の値が正しくない: {value}");
}
