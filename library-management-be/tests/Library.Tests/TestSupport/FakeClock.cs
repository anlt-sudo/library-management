using Microsoft.Extensions.Time.Testing;

namespace Library.Tests.TestSupport;

// "Hôm nay" thay được trong test (FR-032): đồng hồ giả đặt ở 12:00 UTC của ngày chỉ định, múi giờ UTC.
public static class FakeClock
{
    public static FakeTimeProvider At(DateOnly today)
    {
        var clock = new FakeTimeProvider();
        clock.SetLocalTimeZone(TimeZoneInfo.Utc);
        clock.SetUtcNow(new DateTimeOffset(today.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero));
        return clock;
    }
}
