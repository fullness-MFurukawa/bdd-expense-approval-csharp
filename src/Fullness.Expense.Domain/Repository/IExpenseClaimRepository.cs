using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Domain.Repository;

/// <summary>
/// 経費申請のリポジトリ。実装はインフラストラクチャ層に置く。
/// </summary>
public interface IExpenseClaimRepository
{
    /// <summary>
    /// 経費申請を保存する。
    /// </summary>
    /// <param name="claim">経費申請</param>
    void Save(ExpenseClaim claim);

    /// <summary>
    /// 識別子で経費申請を取得する。
    /// </summary>
    /// <param name="id">経費申請の識別子</param>
    /// <returns>経費申請。存在しない場合は null</returns>
    ExpenseClaim? FindById(ExpenseClaimId id);
}
