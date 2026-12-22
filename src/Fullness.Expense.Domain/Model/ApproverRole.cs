namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 承認者の役割。
/// </summary>
public enum ApproverRole
{
    /// <summary>上長</summary>
    Supervisor,

    /// <summary>部門長</summary>
    DepartmentHead,

    /// <summary>経理</summary>
    Accounting,
}
