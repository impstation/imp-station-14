namespace Content.Shared.Gibbing.Events;

[ByRefEvent]
public struct AttemptEntityGibCancelEvent
{
    public EntityUid Target;
    public bool Cancelled;

    /// <summary>Creates a cancellable gib attempt for the target entity.</summary>
    public AttemptEntityGibCancelEvent(EntityUid target)
    {
        Target = target;
        Cancelled = false;
    }
}
