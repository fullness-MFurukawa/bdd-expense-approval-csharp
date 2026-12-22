using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Shared.Exceptions;
using Fullness.Expense.Steps.Common;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// 申請者が登録されていない経費申請を、システムの内部のエラーとすることを検証する（CS-051）。
/// </summary>
/// <remarks>
/// モックは使用せず、実物の SQLite に、操作する社員だけを登録する。
/// </remarks>
[TestClass]
public sealed class OperatorRoleFinderExceptionTest : IDisposable
{
    private readonly InteractorTestConfiguration _configuration = new(new TestClock());

    [TestMethod]
    public void FindThrowsInternalExceptionWhenApplicantIsNotRegistered()
    {
        var operatorId = new EmployeeId("E002");
        _configuration.Execute<IEmployeeRepository>(
            repository => repository.Save(new Employee(operatorId, null, null, false)));

        Assert.ThrowsExactly<InternalException>(
            () => _configuration.Execute<OperatorRoleFinder>(finder => finder.Find(Claim(), operatorId)));
    }

    public void Dispose() => _configuration.Dispose();

    /// <summary>登録されていない社員を申請者とする経費申請を作る。</summary>
    private static ExpenseClaim Claim() =>
        new ExpenseClaimFactory().Create(new ExpenseClaimSnapshot(
            ExpenseClaimId.Generate(), new EmployeeId("E001"), ExpenseType.Transportation, new Money(1_000),
            new DateOnly(2027, 9, 15), "交通費", true, ClaimStatus.PendingApproval,
            new ApprovalRoute([ApproverRole.Supervisor]), []));
}
