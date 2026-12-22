using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Application.Exceptions;

/// <summary>
/// 経費申請が存在しない（REQ-5-E1）。
/// </summary>
/// <remarks>
/// メッセージは開発者向けであり、通知には使用しない。
/// </remarks>
/// <param name="id">存在しない経費申請の識別子</param>
public class ExpenseClaimNotFoundException(ExpenseClaimId id) : Exception($"経費申請が存在しない: {id.Value}");
