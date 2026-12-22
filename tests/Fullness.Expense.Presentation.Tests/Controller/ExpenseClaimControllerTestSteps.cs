using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Steps.Common;
using Reqnroll;

namespace Fullness.Expense.Presentation.Controller;

/// <summary>
/// ExpenseClaimController の結合テストのステップ定義
/// （features/presentation/controller/ExpenseClaimController.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。申請 API への要求の送信と、応答の検証だけを行う。
/// 要求のパス、ヘッダー、本文は、presentation.md「2. API」「3. 本文の形式」に従って組み立てる。
/// 前提の経費申請は、ユースケースを直接実行して作成する。前提の失敗では例外を捕まえず、シナリオを止める。
/// シナリオに記述のない項目には、申請が受け付けられる値を与える。
/// </remarks>
[Binding]
public sealed class ExpenseClaimControllerTestSteps(ControllerTestConfiguration configuration, TestClock clock)
    : IDisposable
{
    private const string BasePath = "/api/expense-claims";

    /// <summary>操作する社員の識別子を指定するヘッダー</summary>
    private const string EmployeeIdHeader = "X-Employee-Id";

    /// <summary>申請者</summary>
    private const string ApplicantId = "E001";

    /// <summary>申請者の上長</summary>
    private const string SupervisorId = "E002";

    /// <summary>申請者の部門長</summary>
    private const string DepartmentHeadId = "E003";

    /// <summary>経理部門の担当者</summary>
    private const string AccountingStaffId = "E004";

    /// <summary>申請者でない社員</summary>
    private const string NonApplicantId = SupervisorId;

    /// <summary>登録されていない社員</summary>
    private const string UnregisteredEmployeeId = "E999";

    /// <summary>シナリオに記述のない種別に与える値</summary>
    private const ExpenseType DefaultType = ExpenseType.Transportation;

    /// <summary>シナリオに記述のない摘要に与える値</summary>
    private const string DefaultDescription = "業務のための経費";

    /// <summary>シナリオに記述のない領収書の有無に与える値</summary>
    private const bool DefaultReceiptAttached = true;

    /// <summary>シナリオに記述のない金額に与える値</summary>
    private static readonly Money DefaultAmount = new(3_000);

    /// <summary>役割ごとの、その役割で操作する社員</summary>
    private static readonly Dictionary<ApproverRole, string> Operators = new()
    {
        [ApproverRole.Supervisor] = SupervisorId,
        [ApproverRole.DepartmentHead] = DepartmentHeadId,
        [ApproverRole.Accounting] = AccountingStaffId,
    };

    /// <summary>種別の、申請 API での表記</summary>
    private static readonly Dictionary<ExpenseType, string> ApiTypes = new()
    {
        [ExpenseType.Transportation] = "TRANSPORTATION",
        [ExpenseType.Meeting] = "MEETING",
        [ExpenseType.Equipment] = "EQUIPMENT",
        [ExpenseType.Entertainment] = "ENTERTAINMENT",
    };

    /// <summary>経費申請の内容の項目の、要求の本文での名前</summary>
    private static readonly Dictionary<string, string> InputItemNames = new()
    {
        ["種別"] = "type",
        ["金額"] = "amount",
        ["発生日"] = "incurredOn",
        ["摘要"] = "description",
        ["領収書の有無"] = "receiptAttached",
    };

    /// <summary>状態コードの理由句（presentation.md「4. 失敗の応答」）</summary>
    private static readonly Dictionary<int, string> ReasonPhrases = new()
    {
        [400] = "Bad Request",
        [404] = "Not Found",
        [409] = "Conflict",
        [422] = "Unprocessable Content",
    };

    /// <summary>前提で申請した経費申請の識別子</summary>
    private Guid? _claimId;

    private HttpResponseMessage? _response;

    /// <summary>応答の本文</summary>
    private JsonObject? _body;

    // ── 前提 ──

    [Given("今日は {日付} である")]
    public void TodayIs(DateOnly today) => clock.SetToday(today);

    [Given("申請者と、申請者の上長、部門長、経理部門の担当者が登録されている")]
    public void EmployeesAreRegistered() =>
        configuration.Execute<IEmployeeRepository>(repository =>
        {
            repository.Save(new Employee(
                new EmployeeId(ApplicantId), new EmployeeId(SupervisorId), new EmployeeId(DepartmentHeadId), false));
            repository.Save(new Employee(new EmployeeId(SupervisorId), null, null, false));
            repository.Save(new Employee(new EmployeeId(DepartmentHeadId), null, null, false));
            repository.Save(new Employee(new EmployeeId(AccountingStaffId), null, null, true));
        });

    [Given("申請者が {金額} の {種別} を申請した")]
    public void ApplicantSubmitted(Money amount, ExpenseType type) =>
        SubmitByUseCase(new ClaimContent(
            type.ToString(), amount.Value, clock.Today, DefaultDescription, DefaultReceiptAttached));

    [Given("申請者が次の内容で申請した:")]
    public void ApplicantSubmittedWithContent(DataTable table)
    {
        var items = StepValueConverter.ToItems(table);
        SubmitByUseCase(new ClaimContent(
            StepValueConverter.ToExpenseType(items["種別"]).ToString(),
            StepValueConverter.ToMoney(items["金額"]).Value,
            StepValueConverter.ToDate(items["発生日"]),
            items["摘要"],
            StepValueConverter.ToReceiptAttached(items["領収書"])));
    }

    [Given("{役割}が経費申請を承認した")]
    public void ApproverApproved(ApproverRole role) =>
        configuration.Execute<IApproveExpenseClaimUseCase>(
            useCase => useCase.Execute(new ApproveExpenseClaimCommand(_claimId!.Value, Operators[role])));

    [Given("{役割}が経費申請を差し戻した")]
    public void ApproverSentBack(ApproverRole role) =>
        configuration.Execute<ISendBackExpenseClaimUseCase>(
            useCase => useCase.Execute(new SendBackExpenseClaimCommand(_claimId!.Value, Operators[role])));

    // ── もし（申請する） ──

    [When("申請者が次の内容で申請する:")]
    public Task ApplicantSubmitsWithContent(DataTable table)
    {
        var items = StepValueConverter.ToItems(table);
        return Submit(ApplicantId, ContentOf(
            StepValueConverter.ToExpenseType(items["種別"]),
            StepValueConverter.ToMoney(items["金額"]),
            StepValueConverter.ToDate(items["発生日"]),
            items["摘要"],
            StepValueConverter.ToReceiptAttached(items["領収書"])));
    }

    [When("申請者が 発生日 {日付}、金額 {金額}、領収書 {領収書} で申請する")]
    public Task ApplicantSubmitsWithDetails(DateOnly incurredOn, Money amount, bool receiptAttached) =>
        Submit(ApplicantId, ContentOf(DefaultType, amount, incurredOn, DefaultDescription, receiptAttached));

    [When("申請者が {入力項目} を入力せずに申請する")]
    public Task ApplicantSubmitsWithout(string item) => Submit(ApplicantId, ContentWithout(item));

    [When("申請者が 摘要 を空にして申請する")]
    public Task ApplicantSubmitsWithEmptyDescription()
    {
        var content = DefaultContent();
        content["description"] = "";
        return Submit(ApplicantId, content);
    }

    [When("申請者が 種別 に {word} を指定して申請する")]
    public Task ApplicantSubmitsWithUndefinedType(string type)
    {
        var content = DefaultContent();
        content["type"] = type;
        return Submit(ApplicantId, content);
    }

    [When("申請者が 金額 {金額}、摘要 を空にして申請する")]
    public Task ApplicantSubmitsWithAmountAndEmptyDescription(Money amount)
    {
        var content = ContentOf(amount, DefaultType);
        content["description"] = "";
        return Submit(ApplicantId, content);
    }

    [When("操作する社員を指定せずに {金額} の {種別} を申請する")]
    public Task SubmitsWithoutEmployee(Money amount, ExpenseType type) => Submit(null, ContentOf(amount, type));

    [When("登録されていない社員が {金額} の {種別} を申請する")]
    public Task UnregisteredEmployeeSubmits(Money amount, ExpenseType type) =>
        Submit(UnregisteredEmployeeId, ContentOf(amount, type));

    // ── もし（承認する、差し戻す） ──

    [When("{役割}が経費申請を承認する")]
    public Task ApproverApproves(ApproverRole role) => Operate(_claimId!.Value, "approval", Operators[role]);

    [When("上長が登録されていない経費申請を承認する")]
    public Task ApprovesUnregisteredClaim() => Operate(Guid.NewGuid(), "approval", SupervisorId);

    [When("{役割}が経費申請を差し戻す")]
    public Task ApproverSendsBack(ApproverRole role) => Operate(_claimId!.Value, "send-back", Operators[role]);

    [When("申請者が経費申請を差し戻す")]
    public Task ApplicantSendsBack() => Operate(_claimId!.Value, "send-back", ApplicantId);

    [When("上長が登録されていない経費申請を差し戻す")]
    public Task SendsBackUnregisteredClaim() => Operate(Guid.NewGuid(), "send-back", SupervisorId);

    // ── もし（修正して再申請する） ──

    [When("申請者が {金額} の {種別} で再申請する")]
    public Task ApplicantResubmits(Money amount, ExpenseType type) =>
        Resubmit(_claimId!.Value, ApplicantId, ContentOf(amount, type));

    [When("申請者が 発生日 {日付}、金額 {金額}、領収書 {領収書} で再申請する")]
    public Task ApplicantResubmitsWithDetails(DateOnly incurredOn, Money amount, bool receiptAttached) =>
        Resubmit(_claimId!.Value, ApplicantId,
            ContentOf(DefaultType, amount, incurredOn, DefaultDescription, receiptAttached));

    [When("申請者が {入力項目} を入力せずに再申請する")]
    public Task ApplicantResubmitsWithout(string item) =>
        Resubmit(_claimId!.Value, ApplicantId, ContentWithout(item));

    [When("申請者でない社員が {金額} の {種別} で再申請する")]
    public Task NonApplicantResubmits(Money amount, ExpenseType type) =>
        Resubmit(_claimId!.Value, NonApplicantId, ContentOf(amount, type));

    [When("申請者が登録されていない経費申請を再申請する")]
    public Task ResubmitsUnregisteredClaim() => Resubmit(Guid.NewGuid(), ApplicantId, DefaultContent());

    // ── もし（参照する、取り下げる、精算する） ──

    [When("経費申請を参照する")]
    public Task FindsClaim() => Find(_claimId!.Value.ToString());

    [When("登録されていない経費申請を参照する")]
    public Task FindsUnregisteredClaim() => Find(Guid.NewGuid().ToString());

    [When("形式の誤った識別子で経費申請を参照する")]
    public Task FindsClaimWithMalformedId() => Find("not-a-uuid");

    [When("申請者が経費申請を取り下げる")]
    public Task ApplicantWithdraws() => Operate(_claimId!.Value, "withdrawal", ApplicantId);

    [When("申請者でない社員が経費申請を取り下げる")]
    public Task NonApplicantWithdraws() => Operate(_claimId!.Value, "withdrawal", NonApplicantId);

    [When("申請者が登録されていない経費申請を取り下げる")]
    public Task WithdrawsUnregisteredClaim() => Operate(Guid.NewGuid(), "withdrawal", ApplicantId);

    [When("{役割}が経費申請を精算する")]
    public Task ApproverSettles(ApproverRole role) => Operate(_claimId!.Value, "settlement", Operators[role]);

    [When("経理が登録されていない経費申請を精算する")]
    public Task SettlesUnregisteredClaim() => Operate(Guid.NewGuid(), "settlement", AccountingStaffId);

    // ── ならば ──

    [Then("応答の状態コードは {int} である")]
    public void ResponseStatusIs(int status) =>
        Assert.AreEqual(status, (int)_response!.StatusCode, $"応答の本文: {_body?.ToJsonString()}");

    [Then("応答の Location は、応答の本文の経費申請を指す")]
    public void LocationPointsToClaim() =>
        Assert.AreEqual($"{BasePath}/{_body!["id"]}", _response!.Headers.Location?.OriginalString);

    /// <summary>
    /// 表に記述した項目が応答の本文にあり、JSON の値が一致することを確かめる。
    /// </summary>
    [Then("応答の本文は、次の内容である:")]
    public void ResponseBodyIs(DataTable table)
    {
        foreach (var (name, expected) in StepValueConverter.ToItems(table))
        {
            Assert.IsTrue(_body!.TryGetPropertyValue(name, out var actual), $"{name} の項目がない");
            Assert.IsTrue(
                JsonNode.DeepEquals(JsonNode.Parse(expected), actual),
                $"{name}: 期待した値は {expected}、応答の値は {actual?.ToJsonString() ?? "null"}");
        }
    }

    [Then("応答の本文の id は、前提で申請した経費申請の識別子である")]
    public void ResponseIdIsSubmittedClaimId() =>
        Assert.AreEqual(_claimId!.Value.ToString(), (string?)_body!["id"]);

    /// <summary>
    /// 状態コード、形式、status、title が一致し、type を含まないことを確かめる。
    /// </summary>
    [Then("応答の本文は、状態コード {int} の Problem Details である")]
    public void ResponseIsProblemDetails(int status)
    {
        ResponseStatusIs(status);
        Assert.AreEqual("application/problem+json", _response!.Content.Headers.ContentType?.MediaType);
        Assert.AreEqual(status, (int?)_body!["status"]);
        Assert.AreEqual(ReasonPhrases[status], (string?)_body["title"]);
        ResponseBodyHasNo("type");
    }

    [Then("応答の本文に {word} の項目はない")]
    public void ResponseBodyHasNo(string item) => Assert.IsFalse(_body!.ContainsKey(item));

    /// <summary>応答を破棄する。</summary>
    public void Dispose() => _response?.Dispose();

    /// <summary>申請者として、ユースケースを直接実行して申請し、経費申請の識別子を記録する。</summary>
    private void SubmitByUseCase(ClaimContent content) =>
        _claimId = configuration.Execute<ISubmitExpenseClaimUseCase, Guid>(
            useCase => useCase.Execute(new SubmitExpenseClaimCommand(ApplicantId, content)).Id);

    private JsonObject DefaultContent() => ContentOf(DefaultAmount, DefaultType);

    private JsonObject ContentWithout(string item)
    {
        var content = DefaultContent();
        content.Remove(InputItemNames[item]);
        return content;
    }

    /// <summary>金額と種別のほかの項目に、受け付けられる値を与える。</summary>
    private JsonObject ContentOf(Money amount, ExpenseType type) =>
        ContentOf(type, amount, clock.Today, DefaultDescription, DefaultReceiptAttached);

    /// <summary>要求の本文を組み立てる。</summary>
    private static JsonObject ContentOf(
        ExpenseType type, Money amount, DateOnly incurredOn, string description, bool receiptAttached) =>
        new()
        {
            ["type"] = ApiTypes[type],
            ["amount"] = amount.Value,
            ["incurredOn"] = incurredOn.ToString("yyyy-MM-dd"),
            ["description"] = description,
            ["receiptAttached"] = receiptAttached,
        };

    private Task Submit(string? employeeId, JsonObject content) =>
        Send(HttpMethod.Post, BasePath, employeeId, content);

    private Task Resubmit(Guid claimId, string employeeId, JsonObject content) =>
        Send(HttpMethod.Post, $"{BasePath}/{claimId}/resubmission", employeeId, content);

    /// <summary>要求の本文のない操作（承認、差戻し、取下げ、精算）を行う。</summary>
    private Task Operate(Guid claimId, string operation, string employeeId) =>
        Send(HttpMethod.Post, $"{BasePath}/{claimId}/{operation}", employeeId, null);

    private Task Find(string claimId) => Send(HttpMethod.Get, $"{BasePath}/{claimId}", null, null);

    /// <summary>要求を送信し、応答と、応答の本文を記録する。</summary>
    private async Task Send(HttpMethod method, string path, string? employeeId, JsonObject? content)
    {
        using var request = new HttpRequestMessage(method, path);
        if (employeeId is not null)
        {
            request.Headers.Add(EmployeeIdHeader, employeeId);
        }

        if (content is not null)
        {
            request.Content = JsonContent.Create(content);
        }

        _response = await configuration.Client.SendAsync(request);
        _body = await _response.Content.ReadFromJsonAsync<JsonObject>();
    }
}
