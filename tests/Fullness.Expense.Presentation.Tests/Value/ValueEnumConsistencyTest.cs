using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Presentation.Value;

/// <summary>
/// プレゼンテーション層の列挙の値が、ドメイン層の列挙の値と、名前と順序ともに一致することを検証する（CS-062）。
/// </summary>
/// <remarks>
/// プレゼンテーション層とアプリケーション層の Adapter は、列挙の値の名前で変換するため、値の名前と順序を一致させる。
/// </remarks>
[TestClass]
public class ValueEnumConsistencyTest
{
    [TestMethod]
    public void ExpenseTypeValueMatchesExpenseType() =>
        CollectionAssert.AreEqual(Enum.GetNames<ExpenseType>(), Enum.GetNames<ExpenseTypeValue>());

    [TestMethod]
    public void ClaimStatusValueMatchesClaimStatus() =>
        CollectionAssert.AreEqual(Enum.GetNames<ClaimStatus>(), Enum.GetNames<ClaimStatusValue>());

    [TestMethod]
    public void ApproverRoleValueMatchesApproverRole() =>
        CollectionAssert.AreEqual(Enum.GetNames<ApproverRole>(), Enum.GetNames<ApproverRoleValue>());
}
