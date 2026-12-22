using Fullness.Expense.Presentation.Request;
using Fullness.Expense.Presentation.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Fullness.Expense.Presentation.Controller;

// 申請 API の説明（OpenAPI）。生成される仕様の説明と応答を、このファイルにまとめる（presentation.md「5. OpenAPI」、CS-055）。
// 要求の対応づけ（パス、ヘッダー、本文）と処理は、ExpenseClaimController.cs に記述する。
// 文面の用語は、要件定義とユビキタス言語に従う。業務の規則は記述せず、要件定義の番号を示す。
[Tags("経費申請")]
public partial class ExpenseClaimController
{
    private const string Json = "application/json";

    /// <summary>失敗の応答の形式（Problem Details）</summary>
    private const string ProblemJson = "application/problem+json";

    private const string EmployeeIdDescription = "操作する社員の識別子";
    private const string ClaimIdDescription = "経費申請の識別子";

    /// <summary>
    /// 経費を申請する（REQ-1）。
    /// </summary>
    /// <param name="employeeId">操作する社員の識別子</param>
    /// <param name="request">経費申請の内容</param>
    /// <returns>登録した経費申請</returns>
    [SwaggerOperation(
        OperationId = "submit",
        Summary = "経費を申請する（REQ-1）",
        Description =
            "申請者が、経費の種別、金額、発生日、摘要、領収書の有無を指定して申請する。" +
            "システムは申請の内容を検証し、金額と種別から承認ルートを決定して、経費申請を承認待ちの状態で登録する。" +
            "検証の規則と承認ルートの決定の規則は、要件定義の REQ-1 に従う。")]
    [SwaggerResponse(
        201,
        "申請を受け付けた。登録した経費申請を返す。`Location` に経費申請の URI を含む。",
        typeof(ExpenseClaimResponse),
        Json)]
    [SwaggerResponse(
        400,
        "入力の形式に誤りがある（必須の項目の未入力、規程にない種別の指定）、または操作する社員の識別子が指定されていない。",
        typeof(ProblemDetails),
        ProblemJson)]
    [SwaggerResponse(409, "操作を受け付けない（登録されていない社員）。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(
        422,
        "申請を受け付けない。`reason` に受け付けない理由（列挙の値の名前）、`detail` に通知する文面を含む。",
        typeof(ProblemDetails),
        ProblemJson)]
    [SwaggerResponse(500, "システムの内部のエラーが発生した。", typeof(ProblemDetails), ProblemJson)]
    public partial ActionResult<ExpenseClaimResponse> Submit(
        [SwaggerParameter(EmployeeIdDescription, Required = true)] string employeeId,
        [SwaggerRequestBody("経費申請の内容", Required = true)] ClaimContentRequest request);

    /// <summary>
    /// 経費申請を承認する（REQ-2）。
    /// </summary>
    /// <param name="employeeId">操作する社員の識別子</param>
    /// <param name="id">経費申請の識別子</param>
    /// <returns>処理の後の経費申請</returns>
    [SwaggerOperation(
        OperationId = "approve",
        Summary = "経費申請を承認する（REQ-2）",
        Description =
            "承認待ちの状態の経費申請を、次の承認者が承認する。" +
            "システムは承認を記録し、承認ルートに次の承認者がいなければ、経費申請を承認済みの状態にする。" +
            "次の承認者がいる場合は、承認待ちの状態のままとする。")]
    [SwaggerResponse(200, "処理の後の経費申請を返す。", typeof(ExpenseClaimResponse), Json)]
    [SwaggerResponse(400, "操作する社員の識別子が指定されていない。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(404, "経費申請が存在しない。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(
        409,
        "操作を受け付けない（次の承認者でない、状態が異なる、登録されていない社員）。",
        typeof(ProblemDetails),
        ProblemJson)]
    [SwaggerResponse(500, "システムの内部のエラーが発生した。", typeof(ProblemDetails), ProblemJson)]
    public partial ExpenseClaimResponse Approve(
        [SwaggerParameter(EmployeeIdDescription, Required = true)] string employeeId,
        [SwaggerParameter(ClaimIdDescription)] Guid id);

    /// <summary>
    /// 経費申請を差し戻す（REQ-3）。
    /// </summary>
    /// <param name="employeeId">操作する社員の識別子</param>
    /// <param name="id">経費申請の識別子</param>
    /// <returns>処理の後の経費申請</returns>
    [SwaggerOperation(
        OperationId = "sendBack",
        Summary = "経費申請を差し戻す（REQ-3）",
        Description = "承認待ちの状態の経費申請を、次の承認者が差し戻す。システムは、経費申請を差戻しの状態にする。")]
    [SwaggerResponse(200, "処理の後の経費申請を返す。", typeof(ExpenseClaimResponse), Json)]
    [SwaggerResponse(400, "操作する社員の識別子が指定されていない。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(404, "経費申請が存在しない。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(
        409,
        "操作を受け付けない（次の承認者でない、状態が異なる、登録されていない社員）。",
        typeof(ProblemDetails),
        ProblemJson)]
    [SwaggerResponse(500, "システムの内部のエラーが発生した。", typeof(ProblemDetails), ProblemJson)]
    public partial ExpenseClaimResponse SendBack(
        [SwaggerParameter(EmployeeIdDescription, Required = true)] string employeeId,
        [SwaggerParameter(ClaimIdDescription)] Guid id);

    /// <summary>
    /// 経費申請を修正して再申請する（REQ-4）。
    /// </summary>
    /// <param name="employeeId">操作する社員の識別子</param>
    /// <param name="id">経費申請の識別子</param>
    /// <param name="request">修正後の経費申請の内容</param>
    /// <returns>処理の後の経費申請</returns>
    [SwaggerOperation(
        OperationId = "resubmit",
        Summary = "経費申請を修正して再申請する（REQ-4）",
        Description =
            "差戻しの状態の経費申請を、申請者が内容を修正して再申請する。" +
            "システムは修正後の申請の内容を検証し、修正後の金額と種別から承認ルートを決定し直す。" +
            "それまでの承認を取り消し、経費申請を承認待ちの状態にする。" +
            "検証の規則と承認ルートの決定の規則は、要件定義の REQ-4 に従う。")]
    [SwaggerResponse(200, "処理の後の経費申請を返す。", typeof(ExpenseClaimResponse), Json)]
    [SwaggerResponse(
        400,
        "入力の形式に誤りがある（必須の項目の未入力、規程にない種別の指定）、または操作する社員の識別子が指定されていない。",
        typeof(ProblemDetails),
        ProblemJson)]
    [SwaggerResponse(404, "経費申請が存在しない。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(
        409,
        "操作を受け付けない（状態が異なる、申請者でない、登録されていない社員）。",
        typeof(ProblemDetails),
        ProblemJson)]
    [SwaggerResponse(
        422,
        "申請を受け付けない。`reason` に受け付けない理由（列挙の値の名前）、`detail` に通知する文面を含む。",
        typeof(ProblemDetails),
        ProblemJson)]
    [SwaggerResponse(500, "システムの内部のエラーが発生した。", typeof(ProblemDetails), ProblemJson)]
    public partial ExpenseClaimResponse Resubmit(
        [SwaggerParameter(EmployeeIdDescription, Required = true)] string employeeId,
        [SwaggerParameter(ClaimIdDescription)] Guid id,
        [SwaggerRequestBody("修正後の経費申請の内容", Required = true)] ClaimContentRequest request);

    /// <summary>
    /// 経費申請を参照する（REQ-5）。
    /// </summary>
    /// <param name="id">経費申請の識別子</param>
    /// <returns>経費申請</returns>
    [SwaggerOperation(
        OperationId = "find",
        Summary = "経費申請を参照する（REQ-5）",
        Description = "指定した経費申請の内容、状態、承認ルート、次の承認者を返す。経費申請の状態は変化しない。")]
    [SwaggerResponse(200, "経費申請を返す。", typeof(ExpenseClaimResponse), Json)]
    [SwaggerResponse(404, "経費申請が存在しない。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(500, "システムの内部のエラーが発生した。", typeof(ProblemDetails), ProblemJson)]
    public partial ExpenseClaimResponse Find([SwaggerParameter(ClaimIdDescription)] Guid id);

    /// <summary>
    /// 経費申請を取り下げる（REQ-6）。
    /// </summary>
    /// <param name="employeeId">操作する社員の識別子</param>
    /// <param name="id">経費申請の識別子</param>
    /// <returns>処理の後の経費申請</returns>
    [SwaggerOperation(
        OperationId = "withdraw",
        Summary = "経費申請を取り下げる（REQ-6）",
        Description =
            "承認待ちまたは差戻しの状態の経費申請を、申請者が取り下げる。システムは、経費申請を取下げ済みの状態にする。")]
    [SwaggerResponse(200, "処理の後の経費申請を返す。", typeof(ExpenseClaimResponse), Json)]
    [SwaggerResponse(400, "操作する社員の識別子が指定されていない。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(404, "経費申請が存在しない。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(
        409,
        "操作を受け付けない（状態が異なる、申請者でない、登録されていない社員）。",
        typeof(ProblemDetails),
        ProblemJson)]
    [SwaggerResponse(500, "システムの内部のエラーが発生した。", typeof(ProblemDetails), ProblemJson)]
    public partial ExpenseClaimResponse Withdraw(
        [SwaggerParameter(EmployeeIdDescription, Required = true)] string employeeId,
        [SwaggerParameter(ClaimIdDescription)] Guid id);

    /// <summary>
    /// 経費申請を精算する（REQ-7）。
    /// </summary>
    /// <param name="employeeId">操作する社員の識別子</param>
    /// <param name="id">経費申請の識別子</param>
    /// <returns>処理の後の経費申請</returns>
    [SwaggerOperation(
        OperationId = "settle",
        Summary = "経費申請を精算する（REQ-7）",
        Description = "承認済みの状態の経費申請を、経理が精算する。システムは、経費申請を精算済みの状態にする。")]
    [SwaggerResponse(200, "処理の後の経費申請を返す。", typeof(ExpenseClaimResponse), Json)]
    [SwaggerResponse(400, "操作する社員の識別子が指定されていない。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(404, "経費申請が存在しない。", typeof(ProblemDetails), ProblemJson)]
    [SwaggerResponse(
        409,
        "操作を受け付けない（状態が異なる、経理でない、登録されていない社員）。",
        typeof(ProblemDetails),
        ProblemJson)]
    [SwaggerResponse(500, "システムの内部のエラーが発生した。", typeof(ProblemDetails), ProblemJson)]
    public partial ExpenseClaimResponse Settle(
        [SwaggerParameter(EmployeeIdDescription, Required = true)] string employeeId,
        [SwaggerParameter(ClaimIdDescription)] Guid id);
}
