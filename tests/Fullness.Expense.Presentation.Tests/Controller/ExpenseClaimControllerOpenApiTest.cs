using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Fullness.Expense.Steps.Common;

namespace Fullness.Expense.Presentation.Controller;

/// <summary>
/// 生成された申請 API の仕様（OpenAPI）と、Swagger UI を検証する（presentation.md「5. OpenAPI」、CS-062）。
/// </summary>
/// <remarks>
/// 操作ごとの応答の状態コードは、presentation.md「操作ごとの応答」の表と一致させる。
/// </remarks>
[TestClass]
public sealed class ExpenseClaimControllerOpenApiTest : IDisposable
{
    private const string Claims = "/api/expense-claims";
    private const string Claim = "/api/expense-claims/{id}";

    private static readonly Operation Submit = new("post", Claims);
    private static readonly Operation Resubmit = new("post", $"{Claim}/resubmission");
    private static readonly Operation Find = new("get", Claim);

    /// <summary>操作ごとの、応答の状態コード</summary>
    private static readonly Dictionary<Operation, string[]> ResponseCodes = new()
    {
        [Submit] = ["201", "400", "409", "422", "500"],
        [new("post", $"{Claim}/approval")] = ["200", "400", "404", "409", "500"],
        [new("post", $"{Claim}/send-back")] = ["200", "400", "404", "409", "500"],
        [Resubmit] = ["200", "400", "404", "409", "422", "500"],
        [Find] = ["200", "404", "500"],
        [new("post", $"{Claim}/withdrawal")] = ["200", "400", "404", "409", "500"],
        [new("post", $"{Claim}/settlement")] = ["200", "400", "404", "409", "500"],
    };

    /// <summary>操作ごとの、操作する社員の識別子の例（サンプルの社員）</summary>
    private static readonly Dictionary<Operation, string> EmployeeIdExamples = new()
    {
        [Submit] = "E001",
        [new("post", $"{Claim}/approval")] = "E002",
        [new("post", $"{Claim}/send-back")] = "E002",
        [Resubmit] = "E001",
        [new("post", $"{Claim}/withdrawal")] = "E001",
        [new("post", $"{Claim}/settlement")] = "E004",
    };

    private readonly ControllerTestConfiguration _configuration = new(new TestClock());

    /// <summary>生成された仕様</summary>
    private JsonNode _spec = null!;

    [TestInitialize]
    public async Task FetchSpec() =>
        _spec = (await _configuration.Client.GetFromJsonAsync<JsonNode>("/v3/api-docs"))!;

    [TestMethod]
    public void ContainsSevenOperationsWithTheirResponses()
    {
        Assert.AreEqual(7, _spec["paths"]!.AsObject().Sum(path => path.Value!.AsObject().Count));

        foreach (var (operation, codes) in ResponseCodes)
        {
            var description = DescriptionOf(operation);
            CollectionAssert.AreEquivalent(
                codes, description["responses"]!.AsObject().Select(response => response.Key).ToList(), $"{operation}");
            Assert.IsFalse(string.IsNullOrWhiteSpace((string?)description["summary"]), $"{operation}");
            Assert.IsFalse(string.IsNullOrWhiteSpace((string?)description["description"]), $"{operation}");
        }
    }

    [TestMethod]
    public void OperationsExceptFindRequireEmployeeIdHeader()
    {
        foreach (var operation in ResponseCodes.Keys)
        {
            var header = HeaderOf(operation);
            if (operation == Find)
            {
                Assert.IsNull(header, $"{operation}");
                continue;
            }

            Assert.AreEqual("X-Employee-Id", (string?)header?["name"], $"{operation}");
            Assert.IsTrue((bool?)header?["required"], $"{operation}");
        }
    }

    [TestMethod]
    public void SubmitAndResubmitTakeClaimContent()
    {
        foreach (var operation in new[] { Submit, Resubmit })
        {
            Assert.AreEqual(
                "#/components/schemas/ClaimContentRequest",
                SchemaOf(DescriptionOf(operation)["requestBody"], "application/json"),
                $"{operation}");
        }
    }

    [TestMethod]
    public void SuccessResponsesReturnExpenseClaim()
    {
        foreach (var (operation, codes) in ResponseCodes)
        {
            Assert.AreEqual(
                "#/components/schemas/ExpenseClaimResponse",
                SchemaOf(DescriptionOf(operation)["responses"]![codes[0]], "application/json"),
                $"{operation}");
        }

        Assert.IsNotNull(DescriptionOf(Submit)["responses"]!["201"]!["headers"]?["Location"]);
    }

    [TestMethod]
    public void FailureResponsesAreProblemDetails()
    {
        foreach (var (operation, codes) in ResponseCodes)
        {
            foreach (var code in codes.Skip(1))
            {
                Assert.AreEqual(
                    "#/components/schemas/ProblemDetails",
                    SchemaOf(DescriptionOf(operation)["responses"]![code], "application/problem+json"),
                    $"{operation} {code}");
            }
        }
    }

    /// <summary>要求の本文の金額と摘要、操作する社員の識別子の、例の値を確かめる。</summary>
    [TestMethod]
    public void RequestsHaveExamples()
    {
        var content = _spec["components"]!["schemas"]!["ClaimContentRequest"]!["properties"]!;
        Assert.AreEqual(3000, (int?)content["amount"]!["examples"]?.AsArray().Single());
        Assert.AreEqual("顧客訪問の交通費", (string?)content["description"]!["examples"]?.AsArray().Single());

        foreach (var (operation, example) in EmployeeIdExamples)
        {
            Assert.AreEqual(example, (string?)HeaderOf(operation)?["example"], $"{operation}");
        }
    }

    /// <summary>転送の後に、Swagger UI のページが返ることを確かめる。</summary>
    [TestMethod]
    public async Task SwaggerUiIsAvailable()
    {
        using var response = await _configuration.Client.GetAsync("/swagger-ui.html");
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("/swagger-ui/index.html", response.RequestMessage!.RequestUri!.AbsolutePath);
    }

    public void Dispose() => _configuration.Dispose();

    private JsonNode DescriptionOf(Operation operation) =>
        _spec["paths"]![operation.Path]![operation.Method]!;

    /// <summary>操作のヘッダーの説明を取得する。ヘッダーがない場合は null とする。</summary>
    private JsonNode? HeaderOf(Operation operation) =>
        (DescriptionOf(operation)["parameters"]?.AsArray() ?? [])
        .SingleOrDefault(parameter => (string?)parameter!["in"] == "header");

    /// <summary>要求または応答の本文の、スキーマの参照を取得する。</summary>
    private static string? SchemaOf(JsonNode? message, string mediaType) =>
        (string?)message?["content"]?[mediaType]?["schema"]?["$ref"];

    /// <summary>操作（HTTP メソッドとパス）</summary>
    private sealed record Operation(string Method, string Path);
}
