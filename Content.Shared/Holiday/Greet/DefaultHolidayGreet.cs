using Content.Shared.Holiday.Interfaces;

namespace Content.Shared.Holiday.Greet
{
    [DataDefinition]
    public sealed partial class DefaultHolidayGreet : IHolidayGreet // imp earlymerge #47039
    {
        public string Greet(HolidayPrototype holiday)
        {
            var holidayName = Loc.GetString(holiday.Name);
            return Loc.GetString("holiday-greet", ("holidayName", holidayName));
        }
    }
}
