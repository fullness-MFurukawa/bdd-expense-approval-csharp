namespace Fullness.Expense.Application.Command;

/// <summary>
/// 経費申請を取り下げるユースケースの入力（REQ-6）。
/// </summary>
/// <remarks>
/// 項目は標準の型とし、ドメイン層の型を使用しない。
/// </remarks>
/// <param name="ClaimId">経費申請の識別子</param>
/// <param name="OperatorId">操作する社員の識別子</param>
public sealed record WithdrawExpenseClaimCommand(Guid ClaimId, string OperatorId);
