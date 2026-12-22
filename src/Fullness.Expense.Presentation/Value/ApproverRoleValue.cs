using System.Text.Json.Serialization;

namespace Fullness.Expense.Presentation.Value;

/// <summary>
/// 応答の本文で使用する承認者の役割。
/// </summary>
/// <remarks>
/// 値の名前と順序は、ドメイン層の ApproverRole と一致させる。プレゼンテーション層は、ドメイン層の列挙を参照せず、この列挙を使用する。
/// </remarks>
[JsonConverter(typeof(UpperSnakeCaseEnumConverter<ApproverRoleValue>))]
public enum ApproverRoleValue
{
    /// <summary>上長</summary>
    Supervisor,

    /// <summary>部門長</summary>
    DepartmentHead,

    /// <summary>経理</summary>
    Accounting,
}
