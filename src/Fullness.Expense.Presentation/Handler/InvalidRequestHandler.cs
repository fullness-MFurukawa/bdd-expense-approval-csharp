using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fullness.Expense.Presentation.Handler;

/// <summary>
/// 入力の形式の誤りを、400 の Problem Details に変換する（presentation.md「入力の形式の誤り（400）」、CS-060）。
/// </summary>
/// <remarks>
/// 文面は定めないため、detail を含めない。
/// </remarks>
public static class InvalidRequestHandler
{
    /// <summary>
    /// 入力の形式の誤りの応答を作成する。
    /// </summary>
    /// <param name="context">入力の形式の検証の結果を持つ、要求の処理の状態</param>
    /// <returns>400 の Problem Details</returns>
    public static IActionResult Handle(ActionContext context) =>
        new ObjectResult(new ProblemDetails { Status = StatusCodes.Status400BadRequest, Title = "Bad Request" })
        {
            StatusCode = StatusCodes.Status400BadRequest,
            ContentTypes = { "application/problem+json" },
        };
}
