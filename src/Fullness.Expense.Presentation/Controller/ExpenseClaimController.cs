using Fullness.Expense.Application.Command;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Presentation.Adapter;
using Fullness.Expense.Presentation.Request;
using Fullness.Expense.Presentation.Response;
using Microsoft.AspNetCore.Mvc;

namespace Fullness.Expense.Presentation.Controller;

/// <summary>
/// 申請 API（presentation.md「2. API」）。OpenAPI の説明は、ExpenseClaimController.OpenApi.cs に記述する（CS-055）。
/// </summary>
/// <remarks>
/// 要求の本文は ClaimContentRequestAdapter で Command の経費申請の内容に変換し、ヘッダーとパスの値と合わせて Command を作成する。
/// ユースケースの結果は ExpenseClaimResponseAdapter で応答の本文に変換する。
/// </remarks>
/// <param name="submitUseCase">申請するユースケース</param>
/// <param name="approveUseCase">承認するユースケース</param>
/// <param name="sendBackUseCase">差し戻すユースケース</param>
/// <param name="resubmitUseCase">修正して再申請するユースケース</param>
/// <param name="findUseCase">参照するユースケース</param>
/// <param name="withdrawUseCase">取り下げるユースケース</param>
/// <param name="settleUseCase">精算するユースケース</param>
/// <param name="requestAdapter">要求の本文を、Command の経費申請の内容に変換する Adapter</param>
/// <param name="responseAdapter">ユースケースの結果を、応答の本文に変換する Adapter</param>
[ApiController]
[Route(BasePath)]
public partial class ExpenseClaimController(
    ISubmitExpenseClaimUseCase submitUseCase,
    IApproveExpenseClaimUseCase approveUseCase,
    ISendBackExpenseClaimUseCase sendBackUseCase,
    IResubmitExpenseClaimUseCase resubmitUseCase,
    IFindExpenseClaimUseCase findUseCase,
    IWithdrawExpenseClaimUseCase withdrawUseCase,
    ISettleExpenseClaimUseCase settleUseCase,
    ClaimContentRequestAdapter requestAdapter,
    ExpenseClaimResponseAdapter responseAdapter)
    : ControllerBase
{
    private const string BasePath = "/api/expense-claims";

    /// <summary>操作する社員の識別子を指定するヘッダー</summary>
    private const string EmployeeIdHeader = "X-Employee-Id";

    [HttpPost]
    [Consumes("application/json")]
    public partial ActionResult<ExpenseClaimResponse> Submit(
        [FromHeader(Name = EmployeeIdHeader)] string employeeId, ClaimContentRequest request)
    {
        var result = submitUseCase.Execute(
            new SubmitExpenseClaimCommand(employeeId, requestAdapter.Convert(request)));
        return Created($"{BasePath}/{result.Id}", responseAdapter.Convert(result));
    }

    [HttpPost("{id:guid}/approval")]
    public partial ExpenseClaimResponse Approve([FromHeader(Name = EmployeeIdHeader)] string employeeId, Guid id) =>
        responseAdapter.Convert(approveUseCase.Execute(new ApproveExpenseClaimCommand(id, employeeId)));

    [HttpPost("{id:guid}/send-back")]
    public partial ExpenseClaimResponse SendBack([FromHeader(Name = EmployeeIdHeader)] string employeeId, Guid id) =>
        responseAdapter.Convert(sendBackUseCase.Execute(new SendBackExpenseClaimCommand(id, employeeId)));

    [HttpPost("{id:guid}/resubmission")]
    [Consumes("application/json")]
    public partial ExpenseClaimResponse Resubmit(
        [FromHeader(Name = EmployeeIdHeader)] string employeeId, Guid id, ClaimContentRequest request) =>
        responseAdapter.Convert(resubmitUseCase.Execute(
            new ResubmitExpenseClaimCommand(id, employeeId, requestAdapter.Convert(request))));

    [HttpGet("{id:guid}")]
    public partial ExpenseClaimResponse Find(Guid id) =>
        responseAdapter.Convert(findUseCase.Execute(new FindExpenseClaimCommand(id)));

    [HttpPost("{id:guid}/withdrawal")]
    public partial ExpenseClaimResponse Withdraw([FromHeader(Name = EmployeeIdHeader)] string employeeId, Guid id) =>
        responseAdapter.Convert(withdrawUseCase.Execute(new WithdrawExpenseClaimCommand(id, employeeId)));

    [HttpPost("{id:guid}/settlement")]
    public partial ExpenseClaimResponse Settle([FromHeader(Name = EmployeeIdHeader)] string employeeId, Guid id) =>
        responseAdapter.Convert(settleUseCase.Execute(new SettleExpenseClaimCommand(id, employeeId)));
}
