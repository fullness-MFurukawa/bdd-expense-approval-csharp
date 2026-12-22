using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Domain.Service;

/// <summary>
/// 承認ルートの決定。金額と種別から承認ルートを決定する。
/// </summary>
/// <remarks>
/// 規則は、対応するシナリオが .feature に存在するものだけを実装する（Java 版 D-022）。
/// </remarks>
[DomainService]
public class ApprovalRoutePolicy
{
    /// <summary>上長のみで承認できる基準額（REQ-1-A1）</summary>
    private static readonly Money SupervisorOnlyLimit = new(10_000);

    /// <summary>経理の承認を必要とする基準額（REQ-1-A2）</summary>
    private static readonly Money AccountingApprovalLimit = new(100_000);

    /// <summary>
    /// 承認ルートを決定する（REQ-1-B、REQ-1-A1 から REQ-1-A3）。
    /// </summary>
    /// <remarks>
    /// 承認ルートは、上長、部門長、経理の順とする。部門長は1回だけ含める。
    /// 経費申請の単体テストでテストダブルに替えるため、virtual とする（CS-024）。
    /// </remarks>
    /// <param name="type">種別</param>
    /// <param name="amount">金額</param>
    /// <returns>承認ルート</returns>
    public virtual ApprovalRoute Decide(ExpenseType type, Money amount)
    {
        List<ApproverRole> roles = [ApproverRole.Supervisor];
        if (amount.IsGreaterThan(SupervisorOnlyLimit) || type == ExpenseType.Entertainment)
        {
            roles.Add(ApproverRole.DepartmentHead);
        }

        if (amount.IsGreaterThan(AccountingApprovalLimit))
        {
            roles.Add(ApproverRole.Accounting);
        }

        return new ApprovalRoute(roles.AsReadOnly());
    }
}
