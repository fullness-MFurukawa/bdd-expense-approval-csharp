namespace Fullness.Expense.Domain.Factory;

/// <summary>
/// Factory の実装であることを表す。
/// </summary>
/// <remarks>
/// ASP.NET Core に依存しない。依存性の注入への登録は、ドメイン層の外の設定（Host.Config）が行う（CS-023）。
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class DomainFactoryAttribute : Attribute;
