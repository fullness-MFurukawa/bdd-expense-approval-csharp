using System.Text.Json.Serialization;

namespace Fullness.Expense.Presentation.Value;

/// <summary>
/// 要求と応答の本文で使用する種別。
/// </summary>
/// <remarks>
/// 値の名前と順序は、ドメイン層の ExpenseType と一致させる。プレゼンテーション層は、ドメイン層の列挙を参照せず、この列挙を使用する。
/// </remarks>
[JsonConverter(typeof(UpperSnakeCaseEnumConverter<ExpenseTypeValue>))]
public enum ExpenseTypeValue
{
    /// <summary>交通費</summary>
    Transportation,

    /// <summary>会議費</summary>
    Meeting,

    /// <summary>備品</summary>
    Equipment,

    /// <summary>交際費</summary>
    Entertainment,
}
