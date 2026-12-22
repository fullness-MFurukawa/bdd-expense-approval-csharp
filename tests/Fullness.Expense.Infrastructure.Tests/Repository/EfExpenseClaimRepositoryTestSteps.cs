using Fullness.Expense.Domain.Factory;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Steps.Common;
using Reqnroll;

namespace Fullness.Expense.Infrastructure.Repository;

/// <summary>
/// EfExpenseClaimRepository の結合テストのステップ定義
/// （features/infrastructure/repository/JpaExpenseClaimRepository.feature。CS-012）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。リポジトリの実装の呼び出しと、結果の照合だけを行う。
/// 表の値の変換は、StepValueConverter を呼び出して行う。
/// 保存する経費申請と、照合に使用する経費申請は、どちらも Factory で作成する。
/// </remarks>
[Binding]
public class EfExpenseClaimRepositoryTestSteps(RepositoryTestConfiguration configuration)
{
    /// <summary>最初に保存した経費申請</summary>
    private ExpenseClaim? _firstSaved;

    /// <summary>最後に保存した経費申請（変更後の経費申請を含む）</summary>
    private ExpenseClaim _lastSaved = null!;

    /// <summary>取得した経費申請</summary>
    private ExpenseClaim? _retrieved;

    // ── 前提 ──

    [Given("次の経費申請を保存した")]
    public void ClaimWasSaved(DataTable table) => Save(NewClaim(StepValueConverter.ToItems(table)));

    // ── もし ──

    [When("次の経費申請を保存する")]
    public void SavesClaim(DataTable table) => Save(NewClaim(StepValueConverter.ToItems(table)));

    [When("保存した経費申請を、次の内容に変更して保存する")]
    public void SavesChangedClaim(DataTable table) => Save(Change(_lastSaved, StepValueConverter.ToItems(table)));

    [When("保存した経費申請の識別子で、経費申請を取得する")]
    public void FindsSavedClaim() => Find(_lastSaved.Id);

    [When("最初に保存した経費申請の識別子で、経費申請を取得する")]
    public void FindsFirstSavedClaim() => Find(_firstSaved!.Id);

    [When("保存していない識別子で、経費申請を取得する")]
    public void FindsUnsavedClaim() => Find(ExpenseClaimId.Generate());

    // ── ならば ──

    [Then("取得した経費申請は、保存した経費申請と同じ内容である")]
    public void RetrievedClaimIsSameAsSaved() => AssertSameContent(_lastSaved);

    [Then("取得した経費申請は、変更後の経費申請と同じ内容である")]
    public void RetrievedClaimIsSameAsChanged() => AssertSameContent(_lastSaved);

    [Then("取得した経費申請は、最初に保存した経費申請と同じ内容である")]
    public void RetrievedClaimIsSameAsFirstSaved() => AssertSameContent(_firstSaved!);

    [Then("経費申請は取得できない")]
    public void ClaimIsNotFound() => Assert.IsNull(_retrieved);

    private void Save(ExpenseClaim claim)
    {
        configuration.Execute<IExpenseClaimRepository>(repository => repository.Save(claim));
        _firstSaved ??= claim;
        _lastSaved = claim;
    }

    private void Find(ExpenseClaimId id) =>
        _retrieved = configuration.Execute<IExpenseClaimRepository, ExpenseClaim?>(
            repository => repository.FindById(id));

    /// <summary>
    /// 経費申請のすべての項目を、承認ルートと承認の記録の順序を含めて照合する。
    /// </summary>
    private void AssertSameContent(ExpenseClaim expected)
    {
        Assert.IsNotNull(_retrieved);
        Assert.AreEqual(expected.Id, _retrieved.Id);
        Assert.AreEqual(expected.ApplicantId, _retrieved.ApplicantId);
        Assert.AreEqual(expected.Type, _retrieved.Type);
        Assert.AreEqual(expected.Amount, _retrieved.Amount);
        Assert.AreEqual(expected.IncurredOn, _retrieved.IncurredOn);
        Assert.AreEqual(expected.Description, _retrieved.Description);
        Assert.AreEqual(expected.ReceiptAttached, _retrieved.ReceiptAttached);
        Assert.AreEqual(expected.Status, _retrieved.Status);
        CollectionAssert.AreEqual(expected.ApprovalRoute.Roles.ToList(), _retrieved.ApprovalRoute.Roles.ToList());
        CollectionAssert.AreEqual(expected.ApprovedRoles.ToList(), _retrieved.ApprovedRoles.ToList());
    }

    /// <summary>
    /// 表のすべての項目から、新しい識別子の経費申請を作る。
    /// </summary>
    private ExpenseClaim NewClaim(IReadOnlyDictionary<string, string> items) =>
        Create(new ExpenseClaimSnapshot(
            ExpenseClaimId.Generate(),
            new EmployeeId(items["申請者"]),
            StepValueConverter.ToExpenseType(items["種別"]),
            StepValueConverter.ToMoney(items["金額"]),
            StepValueConverter.ToDate(items["発生日"]),
            items["摘要"],
            StepValueConverter.ToReceiptAttached(items["領収書の有無"]),
            StepValueConverter.ToClaimStatus(items["状態"]),
            StepValueConverter.ToApprovalRoute(items["承認ルート"]),
            StepValueConverter.ToApprovedRoles(items["承認の記録"])));

    /// <summary>
    /// 同じ識別子で、表に書いた項目だけを変更した経費申請を作る。表に書かない項目は、変更前の値のままとする。
    /// </summary>
    private ExpenseClaim Change(ExpenseClaim before, IReadOnlyDictionary<string, string> changes)
    {
        return Create(new ExpenseClaimSnapshot(
            before.Id,
            before.ApplicantId,
            ChangedOr("種別", StepValueConverter.ToExpenseType, before.Type),
            ChangedOr("金額", StepValueConverter.ToMoney, before.Amount),
            ChangedOr("発生日", StepValueConverter.ToDate, before.IncurredOn),
            ChangedOr("摘要", value => value, before.Description),
            ChangedOr("領収書の有無", StepValueConverter.ToReceiptAttached, before.ReceiptAttached),
            ChangedOr("状態", StepValueConverter.ToClaimStatus, before.Status),
            ChangedOr("承認ルート", StepValueConverter.ToApprovalRoute, before.ApprovalRoute),
            ChangedOr("承認の記録", StepValueConverter.ToApprovedRoles, before.ApprovedRoles)));

        T ChangedOr<T>(string item, Func<string, T> convert, T unchanged) =>
            changes.TryGetValue(item, out var value) ? convert(value) : unchanged;
    }

    private ExpenseClaim Create(ExpenseClaimSnapshot snapshot) =>
        configuration.Execute<IFactory<ExpenseClaimSnapshot, ExpenseClaim>, ExpenseClaim>(
            factory => factory.Create(snapshot));
}
