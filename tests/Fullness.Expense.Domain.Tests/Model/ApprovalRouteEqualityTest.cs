namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 承認ルートの等価性が、役割の並びを順序を含めて比較することを検証する（CS-027、CS-031）。
/// </summary>
/// <remarks>
/// 等しい場合の検証では、リストの参照ではなく中身で比較することを確かめるため、別々に作成したリストを使用する。
/// </remarks>
[TestClass]
public class ApprovalRouteEqualityTest
{
    [TestMethod]
    public void EqualsWhenRolesAreSame()
    {
        var route = Route(ApproverRole.Supervisor, ApproverRole.DepartmentHead);
        var other = Route(ApproverRole.Supervisor, ApproverRole.DepartmentHead);

        Assert.AreEqual(route, other);
    }

    [TestMethod]
    public void NotEqualsWhenOrderIsDifferent()
    {
        var route = Route(ApproverRole.Supervisor, ApproverRole.DepartmentHead);
        var other = Route(ApproverRole.DepartmentHead, ApproverRole.Supervisor);

        Assert.AreNotEqual(route, other);
    }

    [TestMethod]
    public void NotEqualsWhenRoleIsDifferent()
    {
        var route = Route(ApproverRole.Supervisor, ApproverRole.DepartmentHead);
        var other = Route(ApproverRole.Supervisor, ApproverRole.Accounting);

        Assert.AreNotEqual(route, other);
    }

    [TestMethod]
    public void NotEqualsWhenNumberOfRolesIsDifferent()
    {
        var route = Route(ApproverRole.Supervisor, ApproverRole.DepartmentHead);
        var other = Route(ApproverRole.Supervisor, ApproverRole.DepartmentHead, ApproverRole.Accounting);

        Assert.AreNotEqual(route, other);
        Assert.AreNotEqual(other, route);
    }

    [TestMethod]
    public void HashCodeIsSameWhenRolesAreSame()
    {
        var route = Route(ApproverRole.Supervisor, ApproverRole.DepartmentHead);
        var other = Route(ApproverRole.Supervisor, ApproverRole.DepartmentHead);

        Assert.AreEqual(route.GetHashCode(), other.GetHashCode());
    }

    /// <summary>呼び出すごとに、新しいリストで承認ルートを作成する。</summary>
    private static ApprovalRoute Route(params ApproverRole[] roles) => new([.. roles]);
}
