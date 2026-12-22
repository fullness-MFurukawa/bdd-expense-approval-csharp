namespace Fullness.Expense.Host.Config;

/// <summary>
/// 時計を、依存性の注入に登録する。今日の日付は、この時計から取得する（CS-046）。
/// </summary>
public static class ClockConfiguration
{
    /// <summary>
    /// タイムゾーンを Asia/Tokyo に固定した時計を、<see cref="TimeProvider"/> の型で登録する。
    /// </summary>
    /// <param name="services">登録先</param>
    /// <returns>登録先</returns>
    public static IServiceCollection AddClock(this IServiceCollection services) =>
        services.AddSingleton<TimeProvider>(new TokyoTimeProvider());

    /// <summary>
    /// サーバーの既定のタイムゾーンに依存しない時計。
    /// </summary>
    private sealed class TokyoTimeProvider : TimeProvider
    {
        /// <summary>今日の日付を判定するタイムゾーン</summary>
        public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");
    }
}
