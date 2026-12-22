using Fullness.Expense.Domain.Model;
using Fullness.Expense.Steps.Unit;
using Reqnroll;

namespace Fullness.Expense.Domain.Service;

/// <summary>
/// ApprovalRoutePolicy の単体テストのステップ定義（features/domain/service/ApprovalRoutePolicy.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ApprovalRoutePolicy の呼び出しだけを行う。
/// 決定した承認ルートは UnitScenarioContext に設定し、共通ステップ（Steps.Unit）で検証する。
/// </remarks>
[Binding]
public class ApprovalRoutePolicyTestSteps(UnitScenarioContext context)
{
    /// <summary>承認ルートの決定</summary>
    private readonly ApprovalRoutePolicy _approvalRoutePolicy = new();

    [When("{金額} の {種別} の承認ルートを決定する")]
    public void DecidesApprovalRoute(Money amount, ExpenseType type)
    {
        context.ApprovalRoute = _approvalRoutePolicy.Decide(type, amount);
    }
}
