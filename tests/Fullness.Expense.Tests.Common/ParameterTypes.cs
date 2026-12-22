using Fullness.Expense.Domain.Model;
using Reqnroll;

namespace Fullness.Expense.Steps.Common;

/// <summary>
/// ステップ文のパラメータ型。単体テストと結合テストのステップ定義で共通に使用する。
/// </summary>
/// <remarks>
/// パラメータ型は、ステップ文から値を取り出すだけとし、ドメインの値への変換は
/// <see cref="StepValueConverter"/> に任せる。
/// </remarks>
[Binding]
public class ParameterTypes
{
    /// <summary>「2027年9月15日」の形の日付を変換する。</summary>
    [StepArgumentTransformation("([0-9]{4}年[0-9]{1,2}月[0-9]{1,2}日)", Name = "日付")]
    public DateOnly ToDate(string value) => StepValueConverter.ToDate(value);

    /// <summary>「10,000円」の形の金額を変換する。カンマとマイナスの符号を許す。</summary>
    [StepArgumentTransformation("(-?[0-9,]+円)", Name = "金額")]
    public Money ToMoney(string value) => StepValueConverter.ToMoney(value);

    /// <summary>経費の種別を変換する。</summary>
    [StepArgumentTransformation("(交通費|会議費|備品|交際費)", Name = "種別")]
    public ExpenseType ToExpenseType(string value) => StepValueConverter.ToExpenseType(value);

    /// <summary>承認者の役割を変換する。</summary>
    [StepArgumentTransformation("(上長|部門長|経理)", Name = "役割")]
    public ApproverRole ToApproverRole(string value) => StepValueConverter.ToApproverRole(value);

    /// <summary>
    /// 「上長、部門長、経理」の形の承認ルートを変換する。役割を承認の順序に並べ、読点で区切る。
    /// </summary>
    [StepArgumentTransformation(
        "((?:上長|部門長|経理)(?:、(?:上長|部門長|経理))*)",
        Name = "承認ルート")]
    public ApprovalRoute ToApprovalRoute(string value) => StepValueConverter.ToApprovalRoute(value);

    /// <summary>
    /// 「なし」、または「上長、部門長」の形の承認の記録を変換する。役割を承認の順序に並べ、読点で区切る。
    /// </summary>
    [StepArgumentTransformation(
        "(なし|(?:上長|部門長|経理)(?:、(?:上長|部門長|経理))*)",
        Name = "承認の記録")]
    public IReadOnlyList<ApproverRole> ToApprovedRoles(string value) => StepValueConverter.ToApprovedRoles(value);

    /// <summary>経費申請の状態を変換する。</summary>
    [StepArgumentTransformation("(承認待ち|差戻し|承認済み|精算済み|取下げ済み)", Name = "状態")]
    public ClaimStatus ToClaimStatus(string value) => StepValueConverter.ToClaimStatus(value);

    /// <summary>領収書の有無（あり、なし）を変換する。</summary>
    [StepArgumentTransformation("(あり|なし)", Name = "領収書")]
    public bool ToReceiptAttached(string value) => StepValueConverter.ToReceiptAttached(value);

    /// <summary>受け付けない理由を変換する。</summary>
    [StepArgumentTransformation(
        "(金額が下限に満たない|発生日が未来の日付である|申請期限を過ぎている|領収書が添付されていない)",
        Name = "受け付けない理由")]
    public RejectionReason ToRejectionReason(string value) => StepValueConverter.ToRejectionReason(value);

    /// <summary>「」で囲んだ文面を変換する。「」の中だけを返す。</summary>
    [StepArgumentTransformation("「([^」]*)」", Name = "文面")]
    public string ToMessage(string message) => message;

    /// <summary>経費申請の内容の項目の名前を取り出す。名前のまま返す。</summary>
    [StepArgumentTransformation("(種別|金額|発生日|摘要|領収書の有無)", Name = "入力項目")]
    public string ToInputItem(string item) => item;
}
