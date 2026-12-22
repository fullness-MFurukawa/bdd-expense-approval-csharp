using System.Globalization;
using System.Text.RegularExpressions;
using Fullness.Expense.Domain.Model;
using Reqnroll;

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
    /// <summary>「2027年9月15日」の形の日付</summary>
    private static readonly Regex DatePattern = new("^([0-9]{4})年([0-9]{1,2})月([0-9]{1,2})日$");

    /// <summary>「10,000円」の形の金額。カンマとマイナスの符号を許す</summary>
    private static readonly Regex MoneyPattern = new("^(-?[0-9,]+)円$");

    /// <summary>承認ルートと承認の記録の、役割の区切り</summary>
    private const char RoleSeparator = '、';

    /// <summary>承認の記録が無いことを表す値</summary>
    private const string None = "なし";

    private static readonly Dictionary<string, ExpenseType> ExpenseTypes = new()
    {
        ["交通費"] = ExpenseType.Transportation,
        ["会議費"] = ExpenseType.Meeting,
        ["備品"] = ExpenseType.Equipment,
        ["交際費"] = ExpenseType.Entertainment,
    };

    private static readonly Dictionary<string, ApproverRole> ApproverRoles = new()
    {
        ["上長"] = ApproverRole.Supervisor,
        ["部門長"] = ApproverRole.DepartmentHead,
        ["経理"] = ApproverRole.Accounting,
    };

    private static readonly Dictionary<string, ClaimStatus> ClaimStatuses = new()
    {
        ["承認待ち"] = ClaimStatus.PendingApproval,
        ["差戻し"] = ClaimStatus.Returned,
        ["承認済み"] = ClaimStatus.Approved,
        ["精算済み"] = ClaimStatus.Settled,
        ["取下げ済み"] = ClaimStatus.Withdrawn,
    };

    private static readonly Dictionary<string, RejectionReason> RejectionReasons = new()
    {
        ["金額が下限に満たない"] = RejectionReason.AmountBelowMinimum,
        ["発生日が未来の日付である"] = RejectionReason.IncurredDateInFuture,
        ["申請期限を過ぎている"] = RejectionReason.DeadlinePassed,
        ["領収書が添付されていない"] = RejectionReason.ReceiptRequired,
    };

    private static readonly Dictionary<string, bool> ReceiptAttached = new()
    {
        ["あり"] = true,
        ["なし"] = false,
    };

    /// <summary>「2027年9月15日」の形の日付を変換する。</summary>
    public static DateOnly ToDate(string value)
    {
        var groups = Match(DatePattern, value, "日付").Groups;
        return new DateOnly(int.Parse(groups[1].Value), int.Parse(groups[2].Value), int.Parse(groups[3].Value));
    }

    /// <summary>「10,000円」の形の金額を変換する。</summary>
    public static Money ToMoney(string value)
    {
        var digits = Match(MoneyPattern, value, "金額").Groups[1].Value.Replace(",", "");
        return long.TryParse(digits, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var amount)
            ? new Money(amount)
            : throw new ArgumentException($"金額の形式が正しくない: {value}");
    }

    /// <summary>経費の種別（交通費、会議費、備品、交際費）を変換する。</summary>
    public static ExpenseType ToExpenseType(string value) =>
        Lookup(ExpenseTypes, value, "種別");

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

    /// <summary>経費申請の状態（承認待ち、差戻し、承認済み、精算済み、取下げ済み）を変換する。</summary>
    public static ClaimStatus ToClaimStatus(string value) =>
        Lookup(ClaimStatuses, value, "状態");

    /// <summary>領収書の有無（あり、なし）を変換する。</summary>
    public static bool ToReceiptAttached(string value) =>
        Lookup(ReceiptAttached, value, "領収書の有無");

    /// <summary>受け付けない理由を変換する。</summary>
    public static RejectionReason ToRejectionReason(string value) =>
        Lookup(RejectionReasons, value, "受け付けない理由");

    /// <summary>
    /// 項目と値を並べた2列の表を、項目の名前と値の対応に変換する。値は、文字列のまま返す。
    /// </summary>
    /// <remarks>
    /// Reqnroll は、表の1行目を見出しとして扱う。この形の表には見出しがないため、1行目も項目に含める。
    /// </remarks>
    public static IReadOnlyDictionary<string, string> ToItems(DataTable table)
    {
        if (table.Header.Count != 2)
        {
            throw new ArgumentException($"項目と値の2列の表ではない: {table.Header.Count}列");
        }

        string[] firstRow = [.. table.Header];
        var items = new Dictionary<string, string> { [firstRow[0]] = firstRow[1] };
        foreach (var row in table.Rows)
        {
            items.Add(row[0], row[1]);
        }

        return items;
    }

    private static IReadOnlyList<ApproverRole> ToRoles(string value) =>
        [.. value.Split(RoleSeparator).Select(ToApproverRole)];

    private static Match Match(Regex pattern, string value, string item)
    {
        var match = pattern.Match(value);
        return match.Success
            ? match
            : throw new ArgumentException($"{item}の形式が正しくない: {value}");
    }

    private static T Lookup<T>(Dictionary<string, T> values, string value, string item) =>
        values.TryGetValue(value, out var converted)
            ? converted
            : throw new ArgumentException($"{item}の値が正しくない: {value}");
}
