using Fullness.Expense.Domain.Model;
using Reqnroll;

namespace Fullness.Expense.Steps.Unit;

/// <summary>
/// 単体テストの共通ステップ。複数の .feature で使用するステップを定義する。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。結果の検証だけを行う。
/// </remarks>
[Binding]
public class CommonSteps(UnitScenarioContext context)
{
    [Then("承認ルートは {承認ルート} になる")]
    public void ApprovalRouteIs(ApprovalRoute approvalRoute)
    {
        Assert.AreEqual(approvalRoute, context.ApprovalRoute);
    }
}
