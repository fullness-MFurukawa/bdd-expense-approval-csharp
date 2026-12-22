using System.ComponentModel.DataAnnotations;
using Fullness.Expense.Presentation.Value;
using Swashbuckle.AspNetCore.Annotations;

namespace Fullness.Expense.Presentation.Request;

/// <summary>
/// 申請と再申請の要求の本文（経費申請の内容）。
/// </summary>
/// <remarks>
/// 入力の形式の制約を属性で示す（REQ-1-E5、CS-058）。5つの項目は必須とし、摘要は長さ0の文字列を許さない。
/// 値の保持だけを担当する。Command への変換は、Presentation.Adapter の ClaimContentRequestAdapter が行う。
/// </remarks>
[SwaggerSchema("経費申請の内容")]
public sealed record ClaimContentRequest
{
    /// <summary>種別</summary>
    [Required]
    [SwaggerSchema("種別")]
    public ExpenseTypeValue? Type { get; init; }

    /// <summary>金額（円）</summary>
    [Required]
    [SwaggerSchema("金額（円）")]
    public long? Amount { get; init; }

    /// <summary>発生日</summary>
    [Required]
    [SwaggerSchema("発生日")]
    public DateOnly? IncurredOn { get; init; }

    /// <summary>摘要。空白だけの文字列は受け付ける</summary>
    [Required(AllowEmptyStrings = true)]
    [MinLength(1)]
    [SwaggerSchema("摘要")]
    public string? Description { get; init; }

    /// <summary>領収書の有無</summary>
    [Required]
    [SwaggerSchema("領収書の有無")]
    public bool? ReceiptAttached { get; init; }
}
