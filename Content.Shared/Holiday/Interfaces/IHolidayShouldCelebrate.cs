namespace Content.Shared.Holiday.Interfaces
{
    [ImplicitDataDefinitionForInheritors]
    public partial interface IHolidayShouldCelebrate // imp earlymerge #47039
    {
        bool ShouldCelebrate(DateTime date, HolidayPrototype holiday);
    }
}
