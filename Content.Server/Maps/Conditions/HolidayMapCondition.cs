using System.Linq;
using Content.Server.Holiday;
using Content.Shared.Maps;
using Robust.Shared.Prototypes; // imp

namespace Content.Server.Maps.Conditions;

public sealed partial class HolidayMapCondition : GameMapCondition
{
    [DataField("holidays")]
    public List<ProtoId<HolidayPrototype>> Holidays = new(); // imp, changed to a list with protoid validation from a array

    protected override bool CheckImplementation(GameMapPrototype map, IEntityManager entMan) // imp, changed from using Check to using CheckImplemtation
    {
        var holidaySystem = entMan.System<HolidaySystem>(); // imp, used entMan instead of resolving it

        return Holidays.Any(holiday => holidaySystem.IsCurrentlyHoliday(holiday)); // imp, removed inverted
    }
}
