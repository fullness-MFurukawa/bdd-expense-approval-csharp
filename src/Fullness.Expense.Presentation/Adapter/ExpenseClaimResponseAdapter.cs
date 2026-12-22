using Fullness.Expense.Application.Result;
using Fullness.Expense.Presentation.Response;
using Fullness.Expense.Presentation.Value;
using Fullness.Expense.Shared.Adapter;

namespace Fullness.Expense.Presentation.Adapter;

/// <summary>
/// ユースケースの結果を、応答の本文に変換する（presentation.md「1. 構成」）。
/// </summary>
/// <remarks>
/// 種別、状態、役割は、列挙の値の名前から、プレゼンテーション層の列挙に変換する。次の承認者がいない場合は null とする。
/// </remarks>
public class ExpenseClaimResponseAdapter : IAdapter<ExpenseClaimResult, ExpenseClaimResponse>
{
    /// <inheritdoc/>
    public ExpenseClaimResponse Convert(ExpenseClaimResult source) =>
        new(source.Id, source.ApplicantId, Enum.Parse<ExpenseTypeValue>(source.Type), source.Amount,
            source.IncurredOn, source.Description, source.ReceiptAttached,
            Enum.Parse<ClaimStatusValue>(source.Status),
            [.. source.ApprovalRoute.Select(Enum.Parse<ApproverRoleValue>)],
            source.NextApprover is null ? null : Enum.Parse<ApproverRoleValue>(source.NextApprover));
}
