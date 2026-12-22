using System.Collections.Concurrent;
using System.Net;
using System.Text.Json.Nodes;
using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.Result;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Shared.Exceptions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Fullness.Expense.Presentation.Handler;

/// <summary>
/// システムの内部のエラーと、扱っていない例外を、500 の Problem Details に変換することを検証する（CS-060、CS-062）。
/// </summary>
/// <remarks>
/// 応答の detail は利用者に向けた固定の文面とし、原因の詳細を含めず、原因はログに出力する。
/// 例外を発生させるため、参照するユースケースを、例外を送出するテストダブルに替える。
/// </remarks>
[TestClass]
public class ApiExceptionHandlerInternalErrorTest
{
    /// <summary>原因の例外のメッセージ。応答に含まれないことを確かめる</summary>
    private const string CauseMessage = "could not execute statement [select * from expense_claim]";

    /// <summary>InternalException のメッセージ。応答に含まれないことを確かめる</summary>
    private const string InternalMessage = "経費申請の取得に失敗した";

    /// <summary>応答の detail に含める固定の文面（presentation.md「システムの内部のエラー（500）」）</summary>
    private const string ExpectedDetail = "システムでエラーが発生したため、処理を完了できませんでした。";

    [TestMethod]
    public Task InternalExceptionBecomesInternalServerError() =>
        AssertInternalServerError(
            new InternalException(InternalMessage, new InvalidOperationException(CauseMessage)));

    [TestMethod]
    public Task UnhandledExceptionBecomesInternalServerError() =>
        AssertInternalServerError(new InvalidOperationException(CauseMessage));

    private static async Task AssertInternalServerError(Exception exception)
    {
        using var logs = new LogRecorder();
        using var root = new WebApplicationFactory<Program>();
        using var factory = root.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services
            .AddSingleton<IFindExpenseClaimUseCase>(new FindExpenseClaimUseCaseStub(exception))
            .AddSingleton<ILoggerProvider>(logs)));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync($"/api/expense-claims/{Guid.NewGuid()}");

        Assert.AreEqual(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.AreEqual("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync());
        var expected = new JsonObject
        {
            ["title"] = "Internal Server Error",
            ["status"] = 500,
            ["detail"] = ExpectedDetail,
        };
        Assert.IsTrue(JsonNode.DeepEquals(expected, body), $"応答の本文: {body?.ToJsonString()}");

        var error = logs.Entries.Single(entry => entry.Level >= LogLevel.Error);
        Assert.AreEqual("システムの内部のエラー", error.Message);
        Assert.AreSame(exception, error.Exception);
    }

    /// <summary>参照するユースケースのテストダブル。与えられた例外を送出する。</summary>
    private sealed class FindExpenseClaimUseCaseStub(Exception exception) : IFindExpenseClaimUseCase
    {
        public ExpenseClaimResult Execute(FindExpenseClaimCommand command) => throw exception;
    }

    /// <summary>出力されたログを記録する。</summary>
    private sealed class LogRecorder : ILoggerProvider, ILogger
    {
        public ConcurrentQueue<(LogLevel Level, string Message, Exception? Exception)> Entries { get; } = new();

        public ILogger CreateLogger(string categoryName) => this;

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Enqueue((logLevel, formatter(state, exception), exception));

        public void Dispose()
        {
        }
    }
}
