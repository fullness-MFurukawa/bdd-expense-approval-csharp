using Fullness.Expense.Domain.Model;
using Fullness.Expense.Infrastructure.Entity;
using Fullness.Expense.Shared.Adapter;

namespace Fullness.Expense.Infrastructure.Adapter;

/// <summary>
/// 社員と、社員を保存する Entity Framework Core 用のクラスを相互に変換する
/// （infrastructure.md「2. Entity Framework Core 用のクラスと、ドメイン層のクラスの分離」）。
/// </summary>
public class EmployeeEntityAdapter : IBidirectionalAdapter<Employee, EmployeeEntity>
{
    /// <inheritdoc/>
    public EmployeeEntity Convert(Employee source) =>
        new(source.Id.Value, source.SupervisorId?.Value, source.DepartmentHeadId?.Value, source.AccountingStaff);

    /// <inheritdoc/>
    public Employee Restore(EmployeeEntity target) =>
        new(new EmployeeId(target.Id), IdOf(target.SupervisorId), IdOf(target.DepartmentHeadId),
            target.AccountingStaff);

    private static EmployeeId? IdOf(string? value) => value is null ? null : new EmployeeId(value);
}
