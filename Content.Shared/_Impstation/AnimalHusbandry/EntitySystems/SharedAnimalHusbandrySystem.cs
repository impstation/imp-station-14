using System.Diagnostics.CodeAnalysis;
using Content.Shared._Impstation.AnimalHusbandry.Components;
using Content.Shared._Impstation.AnimalHusbandry.Prototypes;
using Content.Shared.EntityTable;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.AnimalHusbandry.EntitySystems;

public sealed partial class SharedAnimalHusbandrySystem : EntitySystem
{
    [Dependency] public readonly IPrototypeManager _prototypeManager = default!;
    [Dependency] public readonly EntityTableSystem _entTableSys = default!;

    /// <summary>
    ///     Attempts to see if the animal is gestating and retrieves the component.
    /// </summary>
    /// <param name="animal">The animal we're checking.</param>
    /// <param name="gestation">The outputted gestation.</param>
    /// <returns>True on success and returns the gestation through <paramref name="gestation"/><br/></returns>
    /// <returns>False on failure and returns null through <paramref name="gestation"/></returns>
    public bool TryGetGestation(EntityUid animal, [NotNullWhen(true)] out Entity<GestatingComponent>? gestation)
    {
        gestation = null;

        if (!TryComp<GestatingComponent>(animal, out var comp))
            return false;

        gestation = (animal, comp);
        return true;
    }

    /// <summary>
    ///     Attempts to see if the animal is an infant.
    /// </summary>
    /// <param name="animal">The animal we're checking.</param>
    /// <param name="infant">The outputted infant comp.</param>
    /// <returns>True on success and returns the infant through <paramref name="infant"/><br/></returns>
    /// <returns>False on failure and returns null through <paramref name="infant"/></returns>
    public bool TryGetInfantStatus(EntityUid animal, [NotNullWhen(true)] out Entity<ImpInfantComponent>? infant)
    {
        infant = null;

        if (!TryComp<ImpInfantComponent>(animal, out var comp))
            return false;

        infant = (animal, comp);
        return true;
    }

    /// <summary>
    ///     Attempts to see if the animal is capable of breeding and retrieve the component.
    /// </summary>
    /// <param name="animal">The animal we're checking.</param>
    /// <param name="breedable">The outputted repro comp.</param>
    /// <returns>True on success and returns the reproductive comp through <paramref name="breedable"/><br/></returns>
    /// <returns>False on failure and returns null through <paramref name="breedable"/></returns>
    public bool TryGetBreedable(EntityUid animal, [NotNullWhen(true)] out Entity<ImpReproductiveComponent>? breedable)
    {
        breedable = null;

        if (!TryComp<ImpReproductiveComponent>(animal, out var comp))
            return false;

        breedable = (animal, comp);
        return true;
    }

    /// <summary>
    ///     Attempts to get the breeding settings ProtoId for the animal.
    /// </summary>
    /// <param name="animal">The animal we're checking.</param>
    /// <param name="settings">The outputted breeding settings.</param>
    /// <returns>True on success and returns the breeding settings ProtoId through <paramref name="settings"/><br/></returns>
    /// <returns>False on failure and returns null through <paramref name="settings"/></returns>
    public bool TryGetBreedSettingsProto(EntityUid animal, [NotNullWhen(true)] out ProtoId<BreedSettingsPrototype>? settings)
    {
        settings = null;

        if (!TryGetBreedable(animal, out var reproComp)
            || reproComp.Value.Comp.BreedSettings == null)
            return false;

        settings = reproComp.Value.Comp.BreedSettings;
        return true;
    }

    /// <summary>
    ///     Attempts to get the breeding settings for the animal.
    /// </summary>
    /// <param name="animal">The animal we're checking.</param>
    /// <param name="settings">The outputted breeding settings.</param>
    /// <returns>True on success and returns the breeding settings through <paramref name="settings"/><br/></returns>
    /// <returns>False on failure and returns null through <paramref name="settings"/></returns>
    public bool TryGetBreedSettings(EntityUid animal, [NotNullWhen(true)] out BreedSettingsPrototype? settings)
    {
        settings = null;

        if (!TryGetBreedable(animal, out var reproComp)
            || !TryGetBreedSettingsProto(animal, out var breedSettings))
            return false;

        // Check all possible Breeding Settings Prototypes to see if one matches.
        foreach (var proto in _prototypeManager.EnumeratePrototypes<BreedSettingsPrototype>())
        {
            if (proto == breedSettings.Value)
            {
                settings = proto;
                return true;
            }
        }
        return false;
    }

    /// <summary>
    ///     Attempts to get the potential offspring for the animal.
    /// </summary>
    /// <param name="animal">The animal we're checking.</param>
    /// <param name="offspring">The outputted offspring hashset.</param>
    /// <returns>True on success and returns the offspring through <paramref name="offspring"/><br/></returns>
    /// <returns>False on failure and returns either null or an empty HashSet through <paramref name="offspring"/></returns>
    public bool TryGetPossibleOffspring(EntityUid animal, [NotNullWhen(true)] out HashSet<EntProtoId>? offspring)
    {
        offspring = null;

        if (!TryGetBreedable(animal, out var reproComp)
            || !TryGetBreedSettingsProto(animal, out var settings))
            return false;

        // Check all possible Breeding Settings Prototypes to see if one matches.
        foreach (var proto in _prototypeManager.EnumeratePrototypes<BreedSettingsPrototype>())
        {
            if (proto != settings.Value)
                continue;

            offspring = new HashSet<EntProtoId>();

            // Add each spawn to the HashSet we're returning
            foreach (var spawn in _entTableSys.GetSpawns(proto.PossibleInfants))
            {
                offspring.Add(spawn);
            }

            return offspring.Count > 0;
        }

        return false;
    }
}
