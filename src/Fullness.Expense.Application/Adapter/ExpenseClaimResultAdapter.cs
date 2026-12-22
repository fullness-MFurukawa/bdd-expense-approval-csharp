using Fullness.Expense.Application.Result;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Shared.Adapter;

namespace Fullness.Expense.Application.Adapter;

/// <summary>
/// 経費申請を、ユースケースの結果に変換する（application.md「Adapter」）。
/// </summary>
/// <remarks>
/// 種別、状態、役割は、列挙の値の名前に変換する。次の承認者がいない場合は null とする。
/// </remarks>
public class ExpenseClaimResultAdapter : IAdapter<ExpenseClaim, ExpenseClaimResult>
{
    /// <inheritdoc/>
    public ExpenseClaimResult Convert(ExpenseClaim source) =>
        new(source.Id.Value, source.ApplicantId.Value, source.Type.ToString(), source.Amount.Value, source.IncurredOn,
            source.Description, source.ReceiptAttached, source.Status.ToString(),
            [.. source.ApprovalRoute.Roles.Select(role => role.ToString())], source.NextApprover()?.ToString());
}
