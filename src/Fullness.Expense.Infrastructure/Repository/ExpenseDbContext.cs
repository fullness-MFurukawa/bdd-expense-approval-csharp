using System.Linq.Expressions;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Infrastructure.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fullness.Expense.Infrastructure.Repository;

/// <summary>
/// Entity Framework Core 用のクラスと、表の対応づけを定める（infrastructure.md「3. データベース」、CS-035）。
/// </summary>
/// <param name="options">データベースの選択を含む設定。Host.Config が与える</param>
public class ExpenseDbContext(DbContextOptions<ExpenseDbContext> options) : DbContext(options)
{
    /// <summary>承認ルートと承認の記録の表で、経費申請の識別子を保持する項目の名前</summary>
    private const string ExpenseClaimId = "ExpenseClaimId";

    /// <summary>経費申請</summary>
    public DbSet<ExpenseClaimEntity> ExpenseClaims => Set<ExpenseClaimEntity>();

    /// <summary>社員</summary>
    public DbSet<EmployeeEntity> Employees => Set<EmployeeEntity>();

    /// <summary>列挙の値を、名前の文字列で保存する。</summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<ExpenseType>().HaveConversion<string>();
        configurationBuilder.Properties<ClaimStatus>().HaveConversion<string>();
        configurationBuilder.Properties<ApproverRole>().HaveConversion<string>();
    }

    /// <summary>表と列への対応づけを定める。</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExpenseClaimEntity>(claim =>
        {
            claim.ToTable("expense_claim");
            claim.HasKey(e => e.Id);
            claim.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
            claim.Property(e => e.ApplicantId).HasColumnName("applicant_id");
            claim.Property(e => e.Type).HasColumnName("type");
            claim.Property(e => e.Amount).HasColumnName("amount");
            claim.Property(e => e.IncurredOn).HasColumnName("incurred_on");
            claim.Property(e => e.Description).HasColumnName("description");
            claim.Property(e => e.ReceiptAttached).HasColumnName("receipt_attached");
            claim.Property(e => e.Status).HasColumnName("status");
            MapRoles(claim, e => e.ApprovalRoute, "expense_claim_approval_route");
            MapRoles(claim, e => e.ApprovedRoles, "expense_claim_approved_role");
        });

        modelBuilder.Entity<EmployeeEntity>(employee =>
        {
            employee.ToTable("employee");
            employee.HasKey(e => e.Id);
            employee.Property(e => e.Id).HasColumnName("id");
            employee.Property(e => e.SupervisorId).HasColumnName("supervisor_id");
            employee.Property(e => e.DepartmentHeadId).HasColumnName("department_head_id");
            employee.Property(e => e.AccountingStaff).HasColumnName("accounting_staff");
        });
    }

    /// <summary>
    /// 役割の並びを、経費申請とは別の表に対応づける。主キーは、経費申請の識別子と、承認の順序の組とする（CS-034）。
    /// </summary>
    private static void MapRoles(
        EntityTypeBuilder<ExpenseClaimEntity> claim,
        Expression<Func<ExpenseClaimEntity, IEnumerable<ApproverRoleEntity>?>> roles,
        string table)
    {
        claim.OwnsMany(roles, role =>
        {
            role.ToTable(table);
            role.Property<Guid>(ExpenseClaimId).HasColumnName("expense_claim_id");
            role.Property(e => e.OrderIndex).HasColumnName("order_index").ValueGeneratedNever();
            role.Property(e => e.Role).HasColumnName("role");
            role.WithOwner().HasForeignKey(ExpenseClaimId);
            role.HasKey(ExpenseClaimId, nameof(ApproverRoleEntity.OrderIndex));
        });
    }
}
