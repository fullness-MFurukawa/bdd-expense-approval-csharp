using Reqnroll;

namespace Fullness.Expense.Domain.Model;

/// <summary>
/// ApprovalRoute の単体テストのステップ定義（features/domain/model/ApprovalRoute.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ApprovalRoute の呼び出しと、結果の検証だけを行う。
/// </remarks>
[Binding]
public class ApprovalRouteTestSteps
{
    /// <summary>承認ルート</summary>
    private ApprovalRoute _approvalRoute = null!;

    /// <summary>次の承認者</summary>
    private ApproverRole? _nextApprover;

    [Given("承認ルートは {承認ルート} である")]
    public void ApprovalRouteIsGiven(ApprovalRoute approvalRoute)
    {
        _approvalRoute = approvalRoute;
    }

    [When("承認の記録が {承認の記録} のときの、次の承認者を求める")]
    public void FindsNextApprover(IReadOnlyList<ApproverRole> approvedRoles)
    {
        _nextApprover = _approvalRoute.NextApprover(approvedRoles);
    }

    [Then("次の承認者は{役割}になる")]
    public void NextApproverIs(ApproverRole role)
    {
        Assert.AreEqual(role, _nextApprover);
    }

    [Then("次の承認者はいない")]
    public void NoNextApprover()
    {
        Assert.IsNull(_nextApprover);
    }
}
