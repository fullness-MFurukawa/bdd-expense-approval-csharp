using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Steps.Unit;

/// <summary>
/// 単体テストのステップ定義のクラスの間で共有する、シナリオごとの状態。
/// </summary>
/// <remarks>
/// Reqnroll が、シナリオごとに新しく作り、ステップ定義のクラスのコンストラクタに注入する（CS-028）。
/// </remarks>
public class UnitScenarioContext
{
    /// <summary>申請を受け付けなかった場合の例外</summary>
    public ClaimRejectedException? ClaimRejected { get; set; }

    /// <summary>検証する承認ルート。承認ルートを決める処理の後に、ステップ定義が設定する</summary>
    public ApprovalRoute? ApprovalRoute { get; set; }
}
