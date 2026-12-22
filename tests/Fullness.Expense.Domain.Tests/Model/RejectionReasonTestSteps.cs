using Reqnroll;

namespace Fullness.Expense.Domain.Model;

/// <summary>
/// RejectionReason の単体テストのステップ定義（features/domain/model/RejectionReason.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。RejectionReason の呼び出しと、結果の検証だけを行う。
/// </remarks>
[Binding]
public class RejectionReasonTestSteps
{
    /// <summary>文面</summary>
    private string? _message;

    [When("受け付けない理由 {受け付けない理由} の文面を求める")]
    public void FindsMessage(RejectionReason reason)
    {
        _message = reason.Message;
    }

    [Then("文面は {文面} になる")]
    public void MessageIs(string expected)
    {
        Assert.AreEqual(expected, _message);
    }
}
