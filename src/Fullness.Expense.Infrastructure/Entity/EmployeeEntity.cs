namespace Fullness.Expense.Infrastructure.Entity;

/// <summary>
/// 社員を保存する Entity Framework Core 用のクラス。
/// </summary>
/// <remarks>
/// 値の保持だけを担当する。社員との変換は、Infrastructure.Adapter の EmployeeEntityAdapter が行う。
/// </remarks>
/// <param name="id">社員の識別子</param>
/// <param name="supervisorId">上長である社員の識別子。上長がいない場合は null</param>
/// <param name="departmentHeadId">部門長である社員の識別子。部門長がいない場合は null</param>
/// <param name="accountingStaff">経理部門の担当者であるかどうか</param>
public class EmployeeEntity(string id, string? supervisorId, string? departmentHeadId, bool accountingStaff)
{
    /// <summary>社員の識別子</summary>
    public string Id { get; private set; } = id;

    /// <summary>上長である社員の識別子。上長がいない場合は null</summary>
    public string? SupervisorId { get; private set; } = supervisorId;

    /// <summary>部門長である社員の識別子。部門長がいない場合は null</summary>
    public string? DepartmentHeadId { get; private set; } = departmentHeadId;

    /// <summary>経理部門の担当者であるかどうか</summary>
    public bool AccountingStaff { get; private set; } = accountingStaff;
}
