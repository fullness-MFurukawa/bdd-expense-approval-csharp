using Fullness.Expense.Application.Command;
using Fullness.Expense.Presentation.Request;
using Fullness.Expense.Shared.Adapter;

namespace Fullness.Expense.Presentation.Adapter;

/// <summary>
/// 要求の本文を、Command の経費申請の内容に変換する（presentation.md「1. 構成」）。
/// </summary>
/// <remarks>
/// 種別は、列挙の値の名前に変換する。必須の項目が入力されていることは、入力の形式の検証で確かめている。
/// </remarks>
public class ClaimContentRequestAdapter : IAdapter<ClaimContentRequest, ClaimContent>
{
    /// <inheritdoc/>
    public ClaimContent Convert(ClaimContentRequest source) =>
        new(source.Type!.Value.ToString(), source.Amount!.Value, source.IncurredOn!.Value, source.Description!,
            source.ReceiptAttached!.Value);
}
