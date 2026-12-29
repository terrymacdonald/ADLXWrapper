using ADLXWrapper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;

namespace ADLXWrapper.FacadeTests;

public class DisplayDtoTests
{
    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(0.0)]
    [InlineData(-60.0)]
    public void Unavailable_refresh_rate_preserves_display_identity_and_raw_value(double refreshRate)
    {
        DisplayDto display = CreateDisplay(refreshRate);

        Assert.False(display.IsRefreshRateAvailable);
        Assert.Equal("Test display", display.Name);
        Assert.Equal((ulong)123, display.UniqueId);
        Assert.Equal(refreshRate, display.RefreshRate);
    }

    [Theory]
    [InlineData(59.94)]
    [InlineData(240.08329397231407)]
    public void Available_refresh_rate_preserves_fractional_precision(double refreshRate)
    {
        DisplayDto display = CreateDisplay(refreshRate);

        Assert.True(display.IsRefreshRateAvailable);
        Assert.Equal(refreshRate, display.RefreshRate);
    }

    [Fact]
    public void Unavailable_refresh_rate_roundtrips_without_changing_json_shape()
    {
        string json = JsonConvert.SerializeObject(CreateDisplay(double.NaN));
        DisplayDto restored = JsonConvert.DeserializeObject<DisplayDto>(json);

        Assert.Null(JObject.Parse(json)["IsRefreshRateAvailable"]);
        Assert.True(double.IsNaN(restored.RefreshRate));
        Assert.False(restored.IsRefreshRateAvailable);
        Assert.Equal("Test display", restored.Name);
    }

    private static DisplayDto CreateDisplay(double refreshRate) =>
        new DisplayDto("Test display", 2560, 1440, refreshRate, 1, 0,
            default, default, default, 123, "test EDID", 1);
}
