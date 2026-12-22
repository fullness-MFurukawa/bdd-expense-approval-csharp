using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Domain.Service;
using Fullness.Expense.Shared.Exceptions;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// 操作する社員の役割を取得する、インタラクターの共通の部品（application.md「操作する社員の役割」）。
/// </summary>
/// <remarks>
/// 役割の判定は、ドメインサービスの <see cref="ApproverRoleResolver"/> が行う。
/// </remarks>
/// <param name="operatorFinder">操作する社員を取得する共通の部品</param>
/// <param name="employeeRepository">社員のリポジトリ</param>
/// <param name="approverRoleResolver">役割の判定</param>
public class OperatorRoleFinder(
    OperatorFinder operatorFinder,
    IEmployeeRepository employeeRepository,
    ApproverRoleResolver approverRoleResolver)
{
    /// <summary>
    /// 経費申請に対する、操作する社員の役割を取得する。
    /// </summary>
    /// <param name="claim">経費申請</param>
    /// <param name="operatorId">操作する社員の識別子</param>
    /// <returns>操作する社員の役割</returns>
    /// <exception cref="OperationNotAllowedException">
    /// 操作する社員が登録されていない場合、または役割なしの場合
    /// </exception>
    /// <exception cref="InternalException">経費申請の申請者が登録されていない場合（CS-051）</exception>
    public ApproverRole Find(ExpenseClaim claim, EmployeeId operatorId)
    {
        var @operator = operatorFinder.Find(operatorId);
        var applicant = employeeRepository.FindById(claim.ApplicantId)
            ?? throw new InternalException($"申請者が登録されていない: {claim.ApplicantId.Value}");
        return approverRoleResolver.Resolve(@operator, applicant) ?? throw new OperationNotAllowedException();
    }
}
