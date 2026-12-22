namespace Fullness.Expense.Application.Command;

/// <summary>
/// 経費申請を修正して再申請するユースケースの入力（REQ-4）。
/// </summary>
/// <remarks>
/// 項目は標準の型とし、ドメイン層の型を使用しない。
/// </remarks>
/// <param name="ClaimId">経費申請の識別子</param>
/// <param name="OperatorId">操作する社員の識別子</param>
/// <param name="Content">経費申請の内容</param>
public sealed record ResubmitExpenseClaimCommand(Guid ClaimId, string OperatorId, ClaimContent Content);
