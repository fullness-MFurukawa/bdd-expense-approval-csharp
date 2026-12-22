namespace Fullness.Expense.Application.Command;

/// <summary>
/// 経費申請の内容。申請と再申請の Command の一部とする。
/// </summary>
/// <remarks>
/// 項目は標準の型とし、ドメイン層の型を使用しない。
/// ドメイン層の値への変換は、Application.Adapter の ClaimContentAdapter が行う。
/// </remarks>
/// <param name="Type">種別（列挙の値の名前）</param>
/// <param name="Amount">金額（円）</param>
/// <param name="IncurredOn">発生日</param>
/// <param name="Description">摘要</param>
/// <param name="ReceiptAttached">領収書の有無</param>
public sealed record ClaimContent(
    string Type,
    long Amount,
    DateOnly IncurredOn,
    string Description,
    bool ReceiptAttached);
