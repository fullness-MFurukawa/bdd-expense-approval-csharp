namespace Fullness.Expense.Steps.Common;

/// <summary>
/// シナリオの中で日付を設定できる時計（CS-046）。
/// </summary>
/// <remarks>
/// アプリケーションの時計に代えて使用する。タイムゾーンは、アプリケーションの時計と同じ Asia/Tokyo とする。
/// </remarks>
public class TestClock : TimeProvider
{
    private DateTimeOffset _utcNow = DateTimeOffset.UtcNow;

    /// <summary>今日の日付を判定するタイムゾーン</summary>
    public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");

    /// <summary>今日の日付</summary>
    public DateOnly Today => DateOnly.FromDateTime(GetLocalNow().DateTime);

    /// <summary>
    /// 今日の日付を設定する。時刻は、その日の始まりとする。
    /// </summary>
    public void SetToday(DateOnly today) =>
        _utcNow = TimeZoneInfo.ConvertTimeToUtc(today.ToDateTime(TimeOnly.MinValue), LocalTimeZone);

    /// <inheritdoc/>
    public override DateTimeOffset GetUtcNow() => _utcNow;
}
