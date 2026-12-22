using System.Net;
using System.Text;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Domain.Repository;
using Fullness.Expense.Presentation.Controller;
using Fullness.Expense.Steps.Common;

namespace Fullness.Expense.Presentation.Request;

/// <summary>
/// シナリオで扱わない、要求の本文の形式を検証する（presentation.md「入力の形式の誤り（400）」、CS-062）。
/// </summary>
/// <remarks>
/// いずれも、.NET の既定の動作に戻すと、結果が変わる形式である（CS-057、CS-058）。
/// 検証する項目のほかには、申請が受け付けられる値を与える。
/// </remarks>
[TestClass]
public sealed class ClaimContentRequestFormatTest : IDisposable
{
    private const string ApplicantId = "E001";

    private readonly ControllerTestConfiguration _configuration;

    public ClaimContentRequestFormatTest()
    {
        var clock = new TestClock();
        clock.SetToday(new DateOnly(2027, 9, 15));
        _configuration = new ControllerTestConfiguration(clock);
        _configuration.Execute<IEmployeeRepository>(
            repository => repository.Save(new Employee(new EmployeeId(ApplicantId), null, null, false)));
    }

    /// <summary>種別は、申請 API の表記と完全に一致する文字列だけを受け付ける。</summary>
    /// <param name="type">種別の JSON の値</param>
    [TestMethod]
    [DataRow("0", DisplayName = "数値")]
    [DataRow("\"0\"", DisplayName = "数値の文字列")]
    [DataRow("\"transportation\"", DisplayName = "小文字")]
    [DataRow("\"TRANSPORTATION,MEETING\"", DisplayName = "複数の名前の組み合わせ")]
    public async Task TypeOtherThanApiNameIsInvalid(string type) =>
        Assert.AreEqual(HttpStatusCode.BadRequest, await Submit(Content(type: type)));

    [TestMethod]
    public async Task ItemNameInDifferentCaseIsInvalid() =>
        Assert.AreEqual(HttpStatusCode.BadRequest, await Submit(Content(amountName: "Amount")));

    [TestMethod]
    public async Task BlankDescriptionIsAccepted() =>
        Assert.AreEqual(HttpStatusCode.Created, await Submit(Content(description: " ")));

    public void Dispose() => _configuration.Dispose();

    /// <summary>要求の本文を、JSON の文字列で組み立てる。</summary>
    private static string Content(
        string type = "\"TRANSPORTATION\"", string amountName = "amount", string description = "業務のための経費") =>
        $$"""
        {
          "type": {{type}},
          "{{amountName}}": 3000,
          "incurredOn": "2027-09-15",
          "description": "{{description}}",
          "receiptAttached": true
        }
        """;

    /// <summary>申請する要求を送信し、応答の状態コードを返す。</summary>
    private async Task<HttpStatusCode> Submit(string content)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/expense-claims")
        {
            Headers = { { "X-Employee-Id", ApplicantId } },
            Content = new StringContent(content, Encoding.UTF8, "application/json"),
        };
        using var response = await _configuration.Client.SendAsync(request);
        return response.StatusCode;
    }
}
