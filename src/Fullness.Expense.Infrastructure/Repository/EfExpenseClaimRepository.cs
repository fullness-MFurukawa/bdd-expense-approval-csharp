using System.Data.Common;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Infrastructure.Adapter;
using Fullness.Expense.Shared.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Fullness.Expense.Infrastructure.Repository;

/// <summary>
/// 経費申請のリポジトリの実装。
/// </summary>
/// <remarks>
/// データベースへのアクセスの例外は、原因を保持した <see cref="InternalException"/> に変換する（CS-038）。
/// ドメイン層のクラスと Entity Framework Core 用のクラスの変換は、<see cref="ExpenseClaimEntityAdapter"/> が行う。
/// </remarks>
/// <param name="context">データベースへの反映と取得を担当する DbContext</param>
/// <param name="adapter">経費申請と、経費申請を保存するクラスを変換する Adapter</param>
public class EfExpenseClaimRepository(ExpenseDbContext context, ExpenseClaimEntityAdapter adapter) : IExpenseClaimRepository
{
    /// <inheritdoc/>
    /// <remarks>
    /// 保存済みの内容を取り除き、変換した内容を加える（CS-036）。
    /// 制約違反などをこの処理の中で検出するため、直ちにデータベースに反映する。
    /// </remarks>
    public void Save(ExpenseClaim claim)
    {
        try
        {
            var saved = context.ExpenseClaims.Find(claim.Id.Value);
            if (saved is not null)
            {
                context.ExpenseClaims.Remove(saved);
            }

            context.ExpenseClaims.Add(adapter.Convert(claim));
            context.SaveChanges();
        }
        catch (Exception e) when (e is DbUpdateException or DbException)
        {
            throw new InternalException("経費申請の保存に失敗した", e);
        }
    }

    /// <inheritdoc/>
    public ExpenseClaim? FindById(ExpenseClaimId id)
    {
        try
        {
            var saved = context.ExpenseClaims.Find(id.Value);
            return saved is null ? null : adapter.Restore(saved);
        }
        catch (DbException e)
        {
            throw new InternalException("経費申請の取得に失敗した", e);
        }
    }
}
