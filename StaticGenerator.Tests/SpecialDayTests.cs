using Xunit;
using HolidayBook.StaticGenerator;
using HolidayBook.StaticGenerator.Models;

namespace StaticGenerator.Tests;

public class SpecialDayTests
{
    private static ResultElement PoliceDay(string description = "警察依內政部規定辦理。") => new()
    {
        Name = "警察節",
        IsHoliday = IsHoliday.是,
        Holidaycategory = "特定節日",
        Description = description
    };

    [Fact]
    public void PoliceDay_OnWeekday_ShouldBeMarkedAsWorkday()
    {
        // 2026-06-15 is a Monday
        var item = PoliceDay();

        Program.ApplySpecialDayRules(item, new DateTime(2026, 6, 15));

        Assert.Equal(IsHoliday.否, item.IsHoliday);
        Assert.Equal("警察節", item.Name);
        Assert.Equal("警察依內政部規定辦理。", item.Description);
    }

    [Fact]
    public void PoliceDay_OnSunday_ShouldKeepWeekendHoliday()
    {
        // Regression case (issue #84): 2025-06-15 is a Sunday, but the source
        // still names it 警察節. The weekend day off must be preserved.
        var item = PoliceDay();

        Program.ApplySpecialDayRules(item, new DateTime(2025, 6, 15));

        Assert.Equal(IsHoliday.是, item.IsHoliday);
    }

    [Fact]
    public void PoliceDay_OnSaturday_ShouldKeepWeekendHoliday()
    {
        // 2030-06-15 is a Saturday
        var item = PoliceDay();

        Program.ApplySpecialDayRules(item, new DateTime(2030, 6, 15));

        Assert.Equal(IsHoliday.是, item.IsHoliday);
    }

    [Fact]
    public void PoliceDay_WithEmptyDescription_ShouldBeFilledIn()
    {
        // The source data leaves the 2027 Police Day description empty.
        var item = PoliceDay(description: "");

        Program.ApplySpecialDayRules(item, new DateTime(2027, 6, 15));

        Assert.Equal(IsHoliday.否, item.IsHoliday);
        Assert.False(string.IsNullOrWhiteSpace(item.Description));
        Assert.Contains("警察", item.Description);
    }

    [Fact]
    public void SoldiersDay_OnWeekday_ShouldBeMarkedAsWorkday()
    {
        // 2025-09-03 is a Wednesday
        var item = new ResultElement
        {
            Name = "軍人節",
            IsHoliday = IsHoliday.是,
            Holidaycategory = "特定節日",
            Description = "軍人依國防部規定辦理。"
        };

        Program.ApplySpecialDayRules(item, new DateTime(2025, 9, 3));

        Assert.Equal(IsHoliday.否, item.IsHoliday);
    }

    [Fact]
    public void OtherNamedDay_ShouldBeUntouched()
    {
        // 2026-10-10 is a Saturday; use a weekday national day instead:
        // 2026-01-01 is a Thursday.
        var item = new ResultElement
        {
            Name = "開國紀念日",
            IsHoliday = IsHoliday.是,
            Holidaycategory = "放假之紀念日及節日",
            Description = "全國各機關學校放假一日。"
        };

        Program.ApplySpecialDayRules(item, new DateTime(2026, 1, 1));

        Assert.Equal(IsHoliday.是, item.IsHoliday);
        Assert.Equal("全國各機關學校放假一日。", item.Description);
    }
}
