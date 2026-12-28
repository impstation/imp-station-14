using Content.Shared._Impstation.Supermatter;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared.Atmos;

namespace Content.Server._Impstation.Supermatter.Systems;

public sealed partial class SupermatterSystem
{
    /// <summary>
    /// Handles environmental damage.
    /// </summary>
    private void HandleDamage(Entity<SupermatterComponent> ent, GasMixture? mix)
    {
        var xform = Transform(ent);
        var gridId = xform.GridUid;

        ent.Comp.DamageArchived = ent.Comp.Damage;

        // We're in space or there is no gas to process
        if (!gridId.HasValue || mix is null || MathHelper.CloseTo(mix.TotalMoles, 0f, 0.0005f)) //#IMP change from == 0f to MathHelper.CloseTo(mix.TotalMoles, 0f, 0.0005f)
        {
            var voidDamage = Math.Max(ent.Comp.Power / 1000 * ent.Comp.DamageMultiplier, 0.1f);

            // IMP TODO: will get changed to use staged threshold sys in future
            ent.Comp.Damage += voidDamage;

            return;
        }

        // Absorbed gas from surrounding area
        var moles = mix.TotalMoles * ent.Comp.GasEfficiency;

        var totalDamage = 0f;

        var tempThreshold = Atmospherics.T0C + SupermatterConstants.HeatPenaltyThreshold;

        // Temperature start to have a positive effect on damage after 350
        var tempDamage = Math.Max(Math.Clamp(moles / 200f, .5f, 1f) * mix.Temperature - tempThreshold * ent.Comp.DynamicHeatResistance, 0f) *
            ent.Comp.MoleHeatPenaltyThreshold / 150f * ent.Comp.DamageMultiplier;
        totalDamage += tempDamage;

        // Power only starts affecting damage when above initial threshold
        var powerDamage = Math.Max(ent.Comp.Power - StagedThreshold.GetLowestThresholdValue(ent.Owner, SupermatterConstants.PowerKey), 0f) / 500f * ent.Comp.DamageMultiplier;
        totalDamage += powerDamage;

        // Mol count only starts affecting damage when it is above 600
        var moleDamage = Math.Max(moles - SupermatterConstants.MolePenaltyThreshold, 0f) / 50f * ent.Comp.DamageMultiplier;
        totalDamage += moleDamage;

        // Healing damage
        if (moles < SupermatterConstants.MolePenaltyThreshold)
        {
            // Only has a net positive effect when the temp is below 313.15, heals up to 2 damage.
            // Psychologists increase this temp min by up to 45 
            var soothingValue = 0f;

            if (_psychologicalSoothingReceiverQuery.TryComp(ent, out var psyReceiver))
                soothingValue = psyReceiver.SoothedCurrent;

            ent.Comp.HeatHealing = Math.Min(mix.Temperature - (tempThreshold + 45f * soothingValue), 0f) / 150f;
            totalDamage += ent.Comp.HeatHealing;
        }
        else
            // IMP TODO: will get changed to use staged threshold sys in future
            ent.Comp.HeatHealing = 0f;

        // remove this mabye, shard is movable
        // Check for space tiles next to SM
        // if (TryComp<MapGridComponent>(gridId, out var grid))
        // {
        //     var localpos = xform.Coordinates.Position;
        //     var tilerefs = Map.GetLocalTilesIntersecting(
        //         gridId.Value,
        //         grid,
        //         new Box2(localpos + new Vector2(-1, -1), localpos + new Vector2(1, 1)));

        //     // We should have 9 tiles in total, any less means there's a space tile nearby
        //     if (tilerefs.Count() < 9)
        //     {
        //         var factor = GetIntegrity(ent.AsNullable()) switch
        //         {
        //             < 10 => 0.0005f,
        //             < 25 => 0.0009f,
        //             < 45 => 0.005f,
        //             < 75 => 0.002f,
        //             _ => 0f
        //         };

        //         totalDamage += Math.Clamp(ent.Comp.Power * factor * ent.Comp.DamageMultiplier, 0, ent.Comp.MaxSpaceExposureDamage);
        //     }
        // }

        var damage = Math.Min(ent.Comp.DamageArchived + SupermatterConstants.MaximumDamagePerCycle * StagedThreshold.GetHighestThresholdValue(ent.Owner, SupermatterConstants.DamageKey), ent.Comp.Damage + totalDamage);

        // Prevent it from going negative
        // IMP TODO: will get changed to use staged threshold sys in future
        ent.Comp.Damage = Math.Clamp(damage, 0, float.PositiveInfinity);

        var actualDamage = ent.Comp.Damage - ent.Comp.DamageArchived;

        // Check if the actual damage is close to zero
        if (MathHelper.CloseTo(actualDamage, 0f, float.Epsilon))
            return;
    }
}
