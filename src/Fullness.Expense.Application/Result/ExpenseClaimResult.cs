namespace Fullness.Expense.Application.Result;

/// <summary>
/// ユースケースの結果（経費申請の内容）。すべてのユースケースで共有する。
/// </summary>
/// <remarks>
/// 項目は標準の型とし、ドメイン層の型を使用しない。種別、状態、役割は、列挙の値の名前で表す。
/// 経費申請からの変換は、Application.Adapter の ExpenseClaimResultAdapter が行う。
/// </remarks>
/// <param name="Id">経費申請の識別子</param>
/// <param name="ApplicantId">申請者（社員の識別子）</param>
/// <param name="Type">種別</param>
/// <param name="Amount">金額（円）</param>
/// <param name="IncurredOn">発生日</param>
/// <param name="Description">摘要</param>
/// <param name="ReceiptAttached">領収書の有無</param>
/// <param name="Status">状態</param>
/// <param name="ApprovalRoute">承認ルート（役割を承認の順序に並べたもの）</param>
/// <param name="NextApprover">次の承認者（役割）。いない場合は null</param>
public sealed record ExpenseClaimResult(
    Guid Id,
    string ApplicantId,
    string Type,
    long Amount,
    DateOnly IncurredOn,
    string Description,
    bool ReceiptAttached,
    string Status,
    IReadOnlyList<string> ApprovalRoute,
    string? NextApprover);
