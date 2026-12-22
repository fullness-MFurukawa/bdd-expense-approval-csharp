using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fullness.Expense.Presentation.Value;

/// <summary>
/// 列挙の値と、申請 API の表記（PENDING_APPROVAL の形）を、JSON の読み書きの際に相互に変換する（CS-013、CS-057）。
/// </summary>
/// <remarks>
/// 読み取りでは、申請 API の表記と完全に一致する文字列だけを受け付ける。
/// 標準の JsonStringEnumConverter は、小文字の名前と、複数の名前の組み合わせも受け付けるため、使用しない。
/// </remarks>
/// <typeparam name="T">列挙</typeparam>
public class UpperSnakeCaseEnumConverter<T> : JsonConverter<T>
    where T : struct, Enum
{
    private static readonly Dictionary<string, T> Values = Enum.GetValues<T>().ToDictionary(ToApiName);

    /// <inheritdoc/>
    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.String && Values.TryGetValue(reader.GetString()!, out var value)
            ? value
            : throw new JsonException();

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
        writer.WriteStringValue(ToApiName(value));

    private static string ToApiName(T value) => JsonNamingPolicy.SnakeCaseUpper.ConvertName(value.ToString());
}
