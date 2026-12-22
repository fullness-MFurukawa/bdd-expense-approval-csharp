using Fullness.Expense.Domain.Factory;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Infrastructure.Entity;
using Fullness.Expense.Shared.Adapter;

namespace Fullness.Expense.Infrastructure.Adapter;

/// <summary>
/// 経費申請と、経費申請を保存する Entity Framework Core 用のクラスを相互に変換する
/// （infrastructure.md「2. Entity Framework Core 用のクラスと、ドメイン層のクラスの分離」）。
/// </summary>
/// <remarks>
/// 復元は、保存された値から <see cref="ExpenseClaimSnapshot"/> を作成し、Factory で経費申請を組み立てる。
/// 検証と承認ルートの決定は行わない。
/// </remarks>
/// <param name="factory">経費申請を組み立てる Factory</param>
public class ExpenseClaimEntityAdapter(IFactory<ExpenseClaimSnapshot, ExpenseClaim> factory)
    : IBidirectionalAdapter<ExpenseClaim, ExpenseClaimEntity>
{
    /// <inheritdoc/>
    public ExpenseClaimEntity Convert(ExpenseClaim source) =>
        new(source.Id.Value, source.ApplicantId.Value, source.Type, source.Amount.Value, source.IncurredOn,
            source.Description, source.ReceiptAttached, source.Status,
            EntitiesOf(source.ApprovalRoute.Roles), EntitiesOf(source.ApprovedRoles));

    /// <inheritdoc/>
    public ExpenseClaim Restore(ExpenseClaimEntity target) =>
        factory.Create(new ExpenseClaimSnapshot(
            new ExpenseClaimId(target.Id), new EmployeeId(target.ApplicantId), target.Type,
            new Money(target.Amount), target.IncurredOn, target.Description, target.ReceiptAttached, target.Status,
            new ApprovalRoute(RolesOf(target.ApprovalRoute)), RolesOf(target.ApprovedRoles)));

    /// <summary>役割の並びを、順序を付けて変換する。</summary>
    private static IEnumerable<ApproverRoleEntity> EntitiesOf(IReadOnlyList<ApproverRole> roles) =>
        roles.Select((role, index) => new ApproverRoleEntity(index, role));

    /// <summary>
    /// 保存した順序で並べて、役割の並びに変換する。データベースから取得した並びの順序は、保証されない（CS-042）。
    /// </summary>
    private static IReadOnlyList<ApproverRole> RolesOf(IReadOnlyList<ApproverRoleEntity> entities) =>
        [.. entities.OrderBy(entity => entity.OrderIndex).Select(entity => entity.Role)];
}
