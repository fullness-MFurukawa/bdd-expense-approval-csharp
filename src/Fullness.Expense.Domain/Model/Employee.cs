namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 社員。
/// </summary>
/// <remarks>
/// 経費精算と同じ領域に置くのは、サンプルとしての簡略化である（Java 版 D-043）。
/// </remarks>
/// <param name="Id">社員の識別子</param>
/// <param name="SupervisorId">上長である社員の識別子。上長がいない場合は null</param>
/// <param name="DepartmentHeadId">部門長である社員の識別子。部門長がいない場合は null</param>
/// <param name="AccountingStaff">経理部門の担当者であるかどうか</param>
public sealed record Employee(
    EmployeeId Id,
    EmployeeId? SupervisorId,
    EmployeeId? DepartmentHeadId,
    bool AccountingStaff);
