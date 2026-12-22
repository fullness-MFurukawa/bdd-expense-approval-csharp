using Fullness.Expense.Domain.Model;
using Reqnroll;

namespace Fullness.Expense.Steps.Common;

/// <summary>
/// ステップ文のパラメータ型。単体テストと結合テストのステップ定義で共通に使用する。
/// </summary>
/// <remarks>
/// パラメータ型は、ステップ文から値を取り出すだけとし、ドメインの値への変換は
/// <see cref="StepValueConverter"/> に任せる。
/// </remarks>
[Binding]
public class ParameterTypes
{
    /// <summary>受け付けない理由を変換する。</summary>
    [StepArgumentTransformation(
        "(金額が下限に満たない|発生日が未来の日付である|申請期限を過ぎている|領収書が添付されていない)",
        Name = "受け付けない理由")]
    public RejectionReason ToRejectionReason(string value) => StepValueConverter.ToRejectionReason(value);

    /// <summary>「」で囲んだ文面を変換する。「」の中だけを返す。</summary>
    [StepArgumentTransformation("「([^」]*)」", Name = "文面")]
    public string ToMessage(string message) => message;
}
