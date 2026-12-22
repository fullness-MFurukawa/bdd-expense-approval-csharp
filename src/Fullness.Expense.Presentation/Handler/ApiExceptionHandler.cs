using System.Text.Json;
using Fullness.Expense.Application.Exceptions;
using Fullness.Expense.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Fullness.Expense.Presentation.Handler;

/// <summary>
/// 例外を Problem Details（RFC 9457）に変換する（presentation.md「4. 失敗の応答」、CS-060）。
/// </summary>
/// <remarks>
/// システムの内部のエラー（InternalException）と、扱っていない例外は、500 とする。
/// 応答には、利用者に向けた固定の文面を含め、原因の詳細を含めない。原因はログに出力する。
/// </remarks>
/// <param name="logger">ログの出力先</param>
public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    /// <summary>システムの内部のエラーの応答に含める、利用者に向けた固定の文面</summary>
    private const string InternalServerErrorDetail =
        "システムでエラーが発生したため、処理を完了できませんでした。";

    /// <inheritdoc/>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = exception switch
        {
            ClaimRejectedException e => ClaimRejected(e),
            OperationNotAllowedException => Problem(StatusCodes.Status409Conflict, "Conflict"),
            ExpenseClaimNotFoundException => Problem(StatusCodes.Status404NotFound, "Not Found"),
            _ => InternalServerError(exception),
        };

        httpContext.Response.StatusCode = problem.Status!.Value;
        await httpContext.Response.WriteAsJsonAsync(
            problem, options: null, contentType: "application/problem+json", cancellationToken);
        return true;
    }

    /// <summary>
    /// 申請を受け付けない場合の応答。受け付けない理由と、通知する文面を含める。
    /// </summary>
    /// <remarks>
    /// 文面は Message で、理由の名前は ReasonName で取得し、RejectionReason を参照しない（CS-022）。
    /// </remarks>
    private static ProblemDetails ClaimRejected(ClaimRejectedException e)
    {
        var problem = Problem(StatusCodes.Status422UnprocessableEntity, "Unprocessable Content");
        problem.Detail = e.Message;
        problem.Extensions["reason"] = JsonNamingPolicy.SnakeCaseUpper.ConvertName(e.ReasonName);
        return problem;
    }

    /// <summary>
    /// システムの内部のエラーの応答。原因をログに出力する。
    /// </summary>
    private ProblemDetails InternalServerError(Exception e)
    {
        logger.LogError(e, "システムの内部のエラー");
        var problem = Problem(StatusCodes.Status500InternalServerError, "Internal Server Error");
        problem.Detail = InternalServerErrorDetail;
        return problem;
    }

    private static ProblemDetails Problem(int status, string title) => new() { Status = status, Title = title };
}
