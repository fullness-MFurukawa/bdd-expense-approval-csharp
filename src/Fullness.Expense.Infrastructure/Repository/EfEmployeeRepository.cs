using System.Data.Common;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Infrastructure.Adapter;
using Fullness.Expense.Shared.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Fullness.Expense.Infrastructure.Repository;

/// <summary>
/// 社員のリポジトリの実装。
/// </summary>
/// <remarks>
/// データベースへのアクセスの例外は、原因を保持した <see cref="InternalException"/> に変換する（CS-038）。
/// ドメイン層のクラスと Entity Framework Core 用のクラスの変換は、<see cref="EmployeeEntityAdapter"/> が行う。
/// </remarks>
/// <param name="context">データベースへの反映と取得を担当する DbContext</param>
/// <param name="adapter">社員と、社員を保存するクラスを変換する Adapter</param>
public class EfEmployeeRepository(ExpenseDbContext context, EmployeeEntityAdapter adapter) : IEmployeeRepository
{
    /// <inheritdoc/>
    /// <remarks>
    /// 保存済みの内容を取り除き、変換した内容を加える（CS-036）。
    /// 制約違反などをこの処理の中で検出するため、直ちにデータベースに反映する。
    /// </remarks>
    public void Save(Employee employee)
    {
        try
        {
            var saved = context.Employees.Find(employee.Id.Value);
            if (saved is not null)
            {
                context.Employees.Remove(saved);
            }

            context.Employees.Add(adapter.Convert(employee));
            context.SaveChanges();
        }
        catch (Exception e) when (e is DbUpdateException or DbException)
        {
            throw new InternalException("社員の保存に失敗した", e);
        }
    }

    /// <inheritdoc/>
    public Employee? FindById(EmployeeId id)
    {
        try
        {
            var saved = context.Employees.Find(id.Value);
            return saved is null ? null : adapter.Restore(saved);
        }
        catch (DbException e)
        {
            throw new InternalException("社員の取得に失敗した", e);
        }
    }
}
