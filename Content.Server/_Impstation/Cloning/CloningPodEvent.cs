/// <summary>
///    Raised after a successful use of the Cloning Pod.
///    Raised on the cloned ent.
/// </summary>
[ByRefEvent]
public record struct CloningPodEvent(EntityUid CloneUid);
