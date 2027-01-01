namespace Content.Shared.Holiday.Interfaces
{
    public interface IHolidayCelebrate // imp earlymerge #47039
    {
        /// <summary>
        ///     This method is called before a round starts.
        ///     Use it to do any fun festive modifications.
        /// </summary>
        void Celebrate(HolidayPrototype holiday);
    }
}
