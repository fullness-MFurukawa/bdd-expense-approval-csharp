using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Application.Interactor;

/// <summary>
/// インタラクターの結合テストのステップ定義のクラスの間で共有する、シナリオごとの状態。
/// </summary>
/// <remarks>
/// Reqnroll が、シナリオごとに新しく作り、ステップ定義のクラスのコンストラクタに注入する。
/// </remarks>
public class InteractorScenarioContext
{
    /// <summary>登録された経費申請の識別子</summary>
    public ExpenseClaimId? ClaimId { get; set; }

    /// <summary>操作の前に、リポジトリから読み直した経費申請</summary>
    public ExpenseClaim? ClaimBefore { get; set; }

    /// <summary>操作を受け付けなかった場合の例外</summary>
    public OperationNotAllowedException? OperationNotAllowed { get; set; }

    /// <summary>経費申請が存在しない場合の例外</summary>
    public ExpenseClaimNotFoundException? ClaimNotFound { get; set; }
}
