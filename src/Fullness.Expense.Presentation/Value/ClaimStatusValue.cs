using System.Text.Json.Serialization;

namespace Fullness.Expense.Presentation.Value;

/// <summary>
/// 応答の本文で使用する経費申請の状態。
/// </summary>
/// <remarks>
/// 値の名前と順序は、ドメイン層の ClaimStatus と一致させる。プレゼンテーション層は、ドメイン層の列挙を参照せず、この列挙を使用する。
/// </remarks>
[JsonConverter(typeof(UpperSnakeCaseEnumConverter<ClaimStatusValue>))]
public enum ClaimStatusValue
{
    /// <summary>承認待ち</summary>
    PendingApproval,

    /// <summary>差戻し</summary>
    Returned,

    /// <summary>承認済み</summary>
    Approved,

    /// <summary>精算済み</summary>
    Settled,

    /// <summary>取下げ済み</summary>
    Withdrawn,
}
