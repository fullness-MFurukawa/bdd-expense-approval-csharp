using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Application.Adapter;

/// <summary>
/// 経費申請の内容を、ドメイン層の型で保持する。<see cref="ClaimContentAdapter"/> の変換先とする。
/// </summary>
/// <param name="Type">種別</param>
/// <param name="Amount">金額</param>
/// <param name="IncurredOn">発生日</param>
/// <param name="Description">摘要</param>
/// <param name="ReceiptAttached">領収書の有無</param>
public sealed record ClaimContentValues(
    ExpenseType Type,
    Money Amount,
    DateOnly IncurredOn,
    string Description,
    bool ReceiptAttached);
