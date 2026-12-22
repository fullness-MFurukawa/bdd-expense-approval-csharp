using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;

namespace Fullness.Expense.Infrastructure.Initializer;

/// <summary>
/// 起動の際に、サンプルの社員を登録する（infrastructure.md「4. サンプルの社員」、CS-041）。
/// </summary>
/// <param name="employeeRepository">社員のリポジトリ</param>
public class SampleEmployeeLoader(IEmployeeRepository employeeRepository)
{
    /// <summary>
    /// サンプルの社員（申請者、上長、部門長、経理部門の担当者）を登録する。表を作成した後に呼び出す。
    /// </summary>
    public void Load()
    {
        var supervisor = new EmployeeId("E002");
        var departmentHead = new EmployeeId("E003");
        employeeRepository.Save(new Employee(new EmployeeId("E001"), supervisor, departmentHead, false));
        employeeRepository.Save(new Employee(supervisor, null, null, false));
        employeeRepository.Save(new Employee(departmentHead, null, null, false));
        employeeRepository.Save(new Employee(new EmployeeId("E004"), null, null, true));
    }
}
