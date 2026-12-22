namespace Fullness.Expense.Domain.Model;

/// <summary>
/// 経費の種別。
/// </summary>
public enum ExpenseType
{
    /// <summary>交通費</summary>
    Transportation,

    /// <summary>会議費</summary>
    Meeting,

    /// <summary>備品</summary>
    Equipment,

    /// <summary>交際費</summary>
    Entertainment,
}
