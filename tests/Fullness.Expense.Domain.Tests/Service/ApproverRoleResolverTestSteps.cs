using Fullness.Expense.Domain.Model;
using Reqnroll;

namespace Fullness.Expense.Domain.Service;

/// <summary>
/// ApproverRoleResolver の単体テストのステップ定義（features/domain/service/ApproverRoleResolver.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。ApproverRoleResolver の呼び出しと、結果の検証だけを行う。
/// 申請者、上長、部門長、経理部門の担当者、それ以外の社員は、それぞれ別の社員とする。
/// 上長と部門長は、経理部門の担当者ではない。
/// </remarks>
[Binding]
public class ApproverRoleResolverTestSteps
{
    /// <summary>申請者</summary>
    private static readonly EmployeeId ApplicantId = new("applicant");

    /// <summary>申請者の上長</summary>
    private static readonly EmployeeId SupervisorId = new("supervisor");

    /// <summary>申請者の部門長</summary>
    private static readonly EmployeeId DepartmentHeadId = new("department-head");

    /// <summary>経理部門の担当者</summary>
    private static readonly EmployeeId AccountingStaffId = new("accounting-staff");

    /// <summary>申請者の上長、部門長、経理部門の担当者のいずれでもない社員</summary>
    private static readonly EmployeeId OtherEmployeeId = new("other-employee");

    /// <summary>役割の判定</summary>
    private readonly ApproverRoleResolver _approverRoleResolver = new();

    /// <summary>申請者が経理部門の担当者であるかどうか</summary>
    private bool _applicantIsAccountingStaff;

    /// <summary>操作する社員。申請者本人の場合は使用せず、判定の時点で申請者とする</summary>
    private Employee _operator = null!;

    /// <summary>操作する社員が申請者本人であるかどうか</summary>
    private bool _operatorIsApplicant;

    /// <summary>役割の判定の結果</summary>
    private ApproverRole? _resolvedRole;

    [Given("申請者には、上長と部門長がいる")]
    public void ApplicantHasSupervisorAndDepartmentHead()
    {
        _applicantIsAccountingStaff = false;
    }

    [Given("申請者は経理部門の担当者である")]
    public void ApplicantIsAccountingStaff()
    {
        _applicantIsAccountingStaff = true;
    }

    [Given("操作する社員は申請者の上長である")]
    public void OperatorIsSupervisorOfApplicant()
    {
        _operator = new Employee(SupervisorId, null, null, false);
    }

    [Given("操作する社員は申請者の部門長である")]
    public void OperatorIsDepartmentHeadOfApplicant()
    {
        _operator = new Employee(DepartmentHeadId, null, null, false);
    }

    [Given("操作する社員は経理部門の担当者である")]
    public void OperatorIsAccountingStaff()
    {
        _operator = new Employee(AccountingStaffId, null, null, true);
    }

    [Given("操作する社員は申請者本人である")]
    public void OperatorIsApplicant()
    {
        _operatorIsApplicant = true;
    }

    [Given("操作する社員は、申請者の上長、部門長、経理部門の担当者のいずれでもない")]
    public void OperatorIsOtherEmployee()
    {
        _operator = new Employee(OtherEmployeeId, null, null, false);
    }

    [When("役割を判定する")]
    public void ResolvesRole()
    {
        var applicant = new Employee(ApplicantId, SupervisorId, DepartmentHeadId, _applicantIsAccountingStaff);
        var operatingEmployee = _operatorIsApplicant ? applicant : _operator;
        _resolvedRole = _approverRoleResolver.Resolve(operatingEmployee, applicant);
    }

    [Then("役割は{役割}になる")]
    public void RoleIs(ApproverRole role)
    {
        Assert.AreEqual(role, _resolvedRole);
    }

    [Then("役割なしになる")]
    public void RoleIsNone()
    {
        Assert.IsNull(_resolvedRole);
    }
}
