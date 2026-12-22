using Fullness.Expense.Application.Command;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Shared.Adapter;

namespace Fullness.Expense.Application.Adapter;

/// <summary>
/// Command の経費申請の内容を、ドメイン層の値に変換する（application.md「Adapter」）。
/// </summary>
public class ClaimContentAdapter : IAdapter<ClaimContent, ClaimContentValues>
{
    /// <inheritdoc/>
    /// <exception cref="ArgumentException">種別が、定義された名前でない場合（CS-048）</exception>
    public ClaimContentValues Convert(ClaimContent source) =>
        new(ExpenseTypeOf(source.Type), new Money(source.Amount), source.IncurredOn, source.Description,
            source.ReceiptAttached);

    /// <summary>
    /// 種別の名前を変換する。Enum.Parse は、数値の文字列や、複数の名前の組み合わせも受け付けるため、
    /// 定義された名前であることを先に確かめる。
    /// </summary>
    private static ExpenseType ExpenseTypeOf(string name) =>
        Enum.GetNames<ExpenseType>().Contains(name)
            ? Enum.Parse<ExpenseType>(name)
            : throw new ArgumentException($"種別の名前が正しくない: {name}");
}
