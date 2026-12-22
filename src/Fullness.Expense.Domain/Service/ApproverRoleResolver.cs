using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Domain.Service;

/// <summary>
/// 役割の判定。操作する社員の役割を、申請者との関係から定める。
/// </summary>
/// <remarks>
/// 判定の順序は、要件定義「6. 制約と前提」に従う。操作する社員が申請者本人であれば役割なしとし、
/// 続けて上長、部門長、経理の順に判定する。いずれにも該当しなければ役割なしとする（Java 版 D-044、D-065）。
/// </remarks>
[DomainService]
public class ApproverRoleResolver
{
    /// <summary>
    /// 役割を判定する。
    /// </summary>
    /// <param name="operator">操作する社員</param>
    /// <param name="applicant">申請者</param>
    /// <returns>操作する社員の役割。役割なしの場合は null</returns>
    public ApproverRole? Resolve(Employee @operator, Employee applicant)
    {
        if (@operator.Id == applicant.Id)
        {
            return null;
        }

        if (@operator.Id == applicant.SupervisorId)
        {
            return ApproverRole.Supervisor;
        }

        if (@operator.Id == applicant.DepartmentHeadId)
        {
            return ApproverRole.DepartmentHead;
        }

        if (@operator.AccountingStaff)
        {
            return ApproverRole.Accounting;
        }

        return null;
    }
}
