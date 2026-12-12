using System.Diagnostics.CodeAnalysis;
using Content.Server.StationEvents.Events;

namespace Content.Server.QB.Slasher.Events;

public abstract class SlasherPulseGameRuleSystem<T> : StationEventSystem<T> where T : IComponent
{
    /// <summary>Chooses a station eligible for station events.</summary>
    protected bool TryGetPulseStation([NotNullWhen(true)] out EntityUid? station)
    {
        return TryGetRandomStation(out station);
    }

    /// <summary>Checks whether the entity currently belongs to the chosen station.</summary>
    protected bool IsOnPulseStation(EntityUid entity, EntityUid? station)
    {
        return station != null && StationSystem.GetOwningStation(entity) == station;
    }
}
