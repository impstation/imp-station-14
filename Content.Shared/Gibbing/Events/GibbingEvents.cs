namespace Content.Shared.Gibbing.Events;

[ByRefEvent]
public struct AttemptEntityGibCancelEvent
{
    public EntityUid Target;
    public bool Cancelled;

    public AttemptEntityGibCancelEvent(EntityUid target)
    {
        Target = target;
        Cancelled = false;
    }
}
