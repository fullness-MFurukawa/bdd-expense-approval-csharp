using Fullness.Expense.Presentation.Value;
using Swashbuckle.AspNetCore.Annotations;

namespace Fullness.Expense.Presentation.Response;

/// <summary>
/// 応答の本文（経費申請）。
/// </summary>
/// <remarks>
/// 値の保持だけを担当する。ユースケースの結果からの変換は、Presentation.Adapter の ExpenseClaimResponseAdapter が行う。
/// </remarks>
/// <param name="Id">経費申請の識別子</param>
/// <param name="ApplicantId">申請者（社員の識別子）</param>
/// <param name="Type">種別</param>
/// <param name="Amount">金額（円）</param>
/// <param name="IncurredOn">発生日</param>
/// <param name="Description">摘要</param>
/// <param name="ReceiptAttached">領収書の有無</param>
/// <param name="Status">状態</param>
/// <param name="ApprovalRoute">承認ルート（役割を承認の順序に並べたもの）</param>
/// <param name="NextApprover">次の承認者（役割）。いない場合は null</param>
[SwaggerSchema("経費申請")]
public sealed record ExpenseClaimResponse(
    [property: SwaggerSchema("経費申請の識別子")] Guid Id,
    [property: SwaggerSchema("申請者（社員の識別子）")] string ApplicantId,
    [property: SwaggerSchema("種別")] ExpenseTypeValue Type,
    [property: SwaggerSchema("金額（円）")] long Amount,
    [property: SwaggerSchema("発生日")] DateOnly IncurredOn,
    [property: SwaggerSchema("摘要")] string Description,
    [property: SwaggerSchema("領収書の有無")] bool ReceiptAttached,
    [property: SwaggerSchema("状態")] ClaimStatusValue Status,
    [property: SwaggerSchema("承認ルート（役割を承認の順序に並べたもの）")]
    IReadOnlyList<ApproverRoleValue> ApprovalRoute,
    [property: SwaggerSchema("次の承認者（役割）。次の承認者がいない場合は null")]
    ApproverRoleValue? NextApprover);
