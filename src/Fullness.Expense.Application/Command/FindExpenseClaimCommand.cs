namespace Fullness.Expense.Application.Command;

/// <summary>
/// 経費申請を参照するユースケースの入力（REQ-5）。
/// </summary>
/// <remarks>
/// 項目は標準の型とし、ドメイン層の型を使用しない。
/// </remarks>
/// <param name="ClaimId">経費申請の識別子</param>
public sealed record FindExpenseClaimCommand(Guid ClaimId);
