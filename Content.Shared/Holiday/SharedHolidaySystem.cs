using Robust.Shared.Prototypes;

namespace Content.Shared.Holiday;

public abstract partial class SharedHolidaySystem : EntitySystem // imp earlymerge #47039
{
    /// <summary>
    /// Returns whether the given holiday prototype ID is currently being celebrated.
    /// </summary>
    public abstract bool IsCurrentlyHoliday(ProtoId<HolidayPrototype>? holiday);
}
