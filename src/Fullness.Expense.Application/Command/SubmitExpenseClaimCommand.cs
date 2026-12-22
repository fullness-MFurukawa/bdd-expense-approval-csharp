namespace Fullness.Expense.Application.Command;

/// <summary>
/// 経費を申請するユースケースの入力（REQ-1）。
/// </summary>
/// <remarks>
/// 項目は標準の型とし、ドメイン層の型を使用しない。
/// </remarks>
/// <param name="OperatorId">操作する社員（申請者）の識別子</param>
/// <param name="Content">経費申請の内容</param>
public sealed record SubmitExpenseClaimCommand(string OperatorId, ClaimContent Content);
