using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Steps.Common;
using Reqnroll;

namespace Fullness.Expense.Infrastructure.Repository;

/// <summary>
/// EfEmployeeRepository の結合テストのステップ定義
/// （features/infrastructure/repository/JpaEmployeeRepository.feature。CS-012）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。リポジトリの実装の呼び出しと、結果の照合だけを行う。
/// 表の上長と部門長の「なし」は、上長または部門長がいないこと（null）を表す。
/// </remarks>
[Binding]
public class EfEmployeeRepositoryTestSteps(RepositoryTestConfiguration configuration)
{
    /// <summary>上長または部門長がいないことを表す表の値</summary>
    private const string None = "なし";

    /// <summary>最初に保存した社員</summary>
    private Employee? _firstSaved;

    /// <summary>最後に保存した社員（変更後の社員を含む）</summary>
    private Employee _lastSaved = null!;

    /// <summary>取得した社員</summary>
    private Employee? _retrieved;

    // ── 前提 ──

    [Given("次の社員を保存した")]
    public void EmployeeWasSaved(DataTable table) => Save(NewEmployee(StepValueConverter.ToItems(table)));

    // ── もし ──

    [When("次の社員を保存する")]
    public void SavesEmployee(DataTable table) => Save(NewEmployee(StepValueConverter.ToItems(table)));

    [When("保存した社員を、次の内容に変更して保存する")]
    public void SavesChangedEmployee(DataTable table) => Save(Change(_lastSaved, StepValueConverter.ToItems(table)));

    [When("保存した社員の識別子で、社員を取得する")]
    public void FindsSavedEmployee() => Find(_lastSaved.Id);

    [When("最初に保存した社員の識別子で、社員を取得する")]
    public void FindsFirstSavedEmployee() => Find(_firstSaved!.Id);

    [When("保存していない識別子で、社員を取得する")]
    public void FindsUnsavedEmployee() => Find(new EmployeeId(Guid.NewGuid().ToString()));

    // ── ならば ──

    [Then("取得した社員は、保存した社員と同じ内容である")]
    public void RetrievedEmployeeIsSameAsSaved() => AssertSameContent(_lastSaved);

    [Then("取得した社員は、変更後の社員と同じ内容である")]
    public void RetrievedEmployeeIsSameAsChanged() => AssertSameContent(_lastSaved);

    [Then("取得した社員は、最初に保存した社員と同じ内容である")]
    public void RetrievedEmployeeIsSameAsFirstSaved() => AssertSameContent(_firstSaved!);

    [Then("社員は取得できない")]
    public void EmployeeIsNotFound() => Assert.IsNull(_retrieved);

    private void Save(Employee employee)
    {
        configuration.Execute<IEmployeeRepository>(repository => repository.Save(employee));
        _firstSaved ??= employee;
        _lastSaved = employee;
    }

    private void Find(EmployeeId id) =>
        _retrieved = configuration.Execute<IEmployeeRepository, Employee?>(repository => repository.FindById(id));

    /// <summary>
    /// 社員のすべての項目（社員の識別子、上長、部門長、経理部門の担当者であるかどうか）を照合する。
    /// </summary>
    private void AssertSameContent(Employee expected) => Assert.AreEqual(expected, _retrieved);

    /// <summary>
    /// 表のすべての項目から、社員を作る。
    /// </summary>
    private static Employee NewEmployee(IReadOnlyDictionary<string, string> items) =>
        new(new EmployeeId(items["社員の識別子"]), EmployeeIdOrNone(items["上長"]), EmployeeIdOrNone(items["部門長"]),
            AccountingStaff(items["経理部門の担当者"]));

    /// <summary>
    /// 同じ識別子で、表に書いた項目だけを変更した社員を作る。表に書かない項目は、変更前の値のままとする。
    /// </summary>
    private static Employee Change(Employee before, IReadOnlyDictionary<string, string> changes) =>
        new(before.Id,
            changes.TryGetValue("上長", out var supervisor) ? EmployeeIdOrNone(supervisor) : before.SupervisorId,
            changes.TryGetValue("部門長", out var head) ? EmployeeIdOrNone(head) : before.DepartmentHeadId,
            changes.TryGetValue("経理部門の担当者", out var staff) ? AccountingStaff(staff) : before.AccountingStaff);

    private static EmployeeId? EmployeeIdOrNone(string value) => value == None ? null : new EmployeeId(value);

    private static bool AccountingStaff(string value) => value switch
    {
        "はい" => true,
        "いいえ" => false,
        _ => throw new ArgumentException($"経理部門の担当者の値が正しくない: {value}"),
    };
}
