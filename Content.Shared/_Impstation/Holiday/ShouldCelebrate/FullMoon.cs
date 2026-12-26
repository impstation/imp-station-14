using Content.Shared.Holiday;
using Content.Shared.Holiday.Interfaces;

namespace Content.Shared._Impstation.Holiday.ShouldCelebrate;

public sealed partial class FullMoon : IHolidayShouldCelebrate
{
    public bool ShouldCelebrate(DateTime date, HolidayPrototype holiday)
    {
        var lunarCycle = 29.53059;
        var tolerance = lunarCycle / 24;
        var newMoonDate = new DateTime(2000, 1, 6, 18, 14, 0, DateTimeKind.Utc);

        var moonPhase = (date - newMoonDate).TotalDays % lunarCycle;

        return moonPhase >= lunarCycle / 2 - tolerance && moonPhase <= lunarCycle / 2 + tolerance;
    }
}
