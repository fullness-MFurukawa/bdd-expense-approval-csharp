using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// 操作する社員を取得する、インタラクターの共通の部品（application.md「登録されていない社員」）。
/// </summary>
/// <param name="employeeRepository">社員のリポジトリ</param>
public class OperatorFinder(IEmployeeRepository employeeRepository)
{
    /// <summary>
    /// 操作する社員を取得する。
    /// </summary>
    /// <param name="id">操作する社員の識別子</param>
    /// <returns>操作する社員</returns>
    /// <exception cref="OperationNotAllowedException">操作する社員が登録されていない場合</exception>
    public Employee Find(EmployeeId id) =>
        employeeRepository.FindById(id) ?? throw new OperationNotAllowedException();
}
