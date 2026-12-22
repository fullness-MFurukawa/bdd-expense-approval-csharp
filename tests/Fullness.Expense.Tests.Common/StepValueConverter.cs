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
    /// <summary>承認ルートと承認の記録の、役割の区切り</summary>
    private const char RoleSeparator = '、';

    /// <summary>承認の記録が無いことを表す値</summary>
    private const string None = "なし";

    private static readonly Dictionary<string, ApproverRole> ApproverRoles = new()
    {
        ["上長"] = ApproverRole.Supervisor,
        ["部門長"] = ApproverRole.DepartmentHead,
        ["経理"] = ApproverRole.Accounting,
    };

    private static readonly Dictionary<string, RejectionReason> RejectionReasons = new()
    {
        ["金額が下限に満たない"] = RejectionReason.AmountBelowMinimum,
        ["発生日が未来の日付である"] = RejectionReason.IncurredDateInFuture,
        ["申請期限を過ぎている"] = RejectionReason.DeadlinePassed,
        ["領収書が添付されていない"] = RejectionReason.ReceiptRequired,
    };

    /// <summary>承認者の役割（上長、部門長、経理）を変換する。</summary>
    public static ApproverRole ToApproverRole(string value) =>
        Lookup(ApproverRoles, value, "役割");

    /// <summary>
    /// 「上長、部門長、経理」の形の承認ルートを変換する。役割を承認の順序に並べ、読点で区切る。
    /// </summary>
    public static ApprovalRoute ToApprovalRoute(string value) => new(ToRoles(value));

    /// <summary>
    /// 「なし」、または「上長、部門長」の形の承認の記録を変換する。役割を承認の順序に並べ、読点で区切る。
    /// </summary>
    public static IReadOnlyList<ApproverRole> ToApprovedRoles(string value) =>
        value == None ? [] : ToRoles(value);

    /// <summary>受け付けない理由を変換する。</summary>
    public static RejectionReason ToRejectionReason(string value) =>
        Lookup(RejectionReasons, value, "受け付けない理由");

    private static IReadOnlyList<ApproverRole> ToRoles(string value) =>
        [.. value.Split(RoleSeparator).Select(ToApproverRole)];

    private static T Lookup<T>(Dictionary<string, T> values, string value, string item) =>
        values.TryGetValue(value, out var converted)
            ? converted
            : throw new ArgumentException($"{item}の値が正しくない: {value}");
}
