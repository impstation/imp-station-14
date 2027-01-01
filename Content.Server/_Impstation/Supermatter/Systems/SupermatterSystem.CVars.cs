using Content.Shared._EE.CCVar;
using Content.Shared._EE.Supermatter.Components;
using Robust.Shared.Configuration;

namespace Content.Server._EE.Supermatter.Systems;

public sealed partial class SupermatterSystem
{
    [Dependency] private readonly IConfigurationManager _config = default!;

    private float _singulooseMolesModifier;
    private bool _doSingulooseDelam;
    private float _tesloosePowerModifier;
    private bool _doTeslooseDelam;
    private float _powerPenaltyThreshold;
    private float _severePowerPenaltyThreshold;
    private float _criticalPowerPenaltyThreshold;
    private float _ammoniaConsumptionPressure;
    private float _ammoniaPressureScaling;
    private float _ammoniaGasMixScaling;
    private float _ammoniaPowerGain;
    private bool _doForceDelam;
    private DelamType _forcedDelamType;
    private float _heatPenaltyThreshold;
    private float _matterPowerConversion;
    private float _moleHeatPenalty;
    private float _molePenaltyThreshold;
    private float _oxygenReleaseModifier;
    private float _plasmaReleaseModifier;
    private float _radsBase;
    private float _radsModifier;
    private float _reactionPowerModifier;
    private float _thermalReleaseModifier;
    private float _yellTimer;

    private void InitializeCVars()
    {
        Subs.CVar(_config, EECCVars.SupermatterSingulooseMolesModifier, value => _singulooseMolesModifier = value, true);
        Subs.CVar(_config, EECCVars.SupermatterDoSingulooseDelam, value => _doSingulooseDelam = value, true);
        Subs.CVar(_config, EECCVars.SupermatterTesloosePowerModifier, value => _tesloosePowerModifier = value, true);
        Subs.CVar(_config, EECCVars.SupermatterDoTeslooseDelam, value => _doTeslooseDelam = value, true);
        Subs.CVar(_config, EECCVars.SupermatterPowerPenaltyThreshold, value => _powerPenaltyThreshold = value, true);
        Subs.CVar(_config, EECCVars.SupermatterSeverePowerPenaltyThreshold, value => _severePowerPenaltyThreshold = value, true);
        Subs.CVar(_config, EECCVars.SupermatterCriticalPowerPenaltyThreshold, value => _criticalPowerPenaltyThreshold = value, true);
        Subs.CVar(_config, EECCVars.SupermatterAmmoniaConsumptionPressure, value => _ammoniaConsumptionPressure = value, true);
        Subs.CVar(_config, EECCVars.SupermatterAmmoniaPressureScaling, value => _ammoniaPressureScaling = value, true);
        Subs.CVar(_config, EECCVars.SupermatterAmmoniaGasMixScaling, value => _ammoniaGasMixScaling = value, true);
        Subs.CVar(_config, EECCVars.SupermatterAmmoniaPowerGain, value => _ammoniaPowerGain = value, true);
        Subs.CVar(_config, EECCVars.SupermatterDoForceDelam, value => _doForceDelam = value, true);
        Subs.CVar(_config, EECCVars.SupermatterForcedDelamType, value => _forcedDelamType = value, true);
        Subs.CVar(_config, EECCVars.SupermatterHeatPenaltyThreshold, value => _heatPenaltyThreshold = value, true);
        Subs.CVar(_config, EECCVars.SupermatterMatterPowerConversion, value => _matterPowerConversion = value, true);
        Subs.CVar(_config, EECCVars.SupermatterMoleHeatPenalty, value => _moleHeatPenalty = value, true);
        Subs.CVar(_config, EECCVars.SupermatterMolePenaltyThreshold, value => _molePenaltyThreshold = value, true);
        Subs.CVar(_config, EECCVars.SupermatterOxygenReleaseModifier, value => _oxygenReleaseModifier = value, true);
        Subs.CVar(_config, EECCVars.SupermatterPlasmaReleaseModifier, value => _plasmaReleaseModifier = value, true);
        Subs.CVar(_config, EECCVars.SupermatterRadsBase, value => _radsBase = value, true);
        Subs.CVar(_config, EECCVars.SupermatterRadsModifier, value => _radsModifier = value, true);
        Subs.CVar(_config, EECCVars.SupermatterReactionPowerModifier, value => _reactionPowerModifier = value, true);
        Subs.CVar(_config, EECCVars.SupermatterThermalReleaseModifier, value => _thermalReleaseModifier = value, true);
        Subs.CVar(_config, EECCVars.SupermatterYellTimer, value => _yellTimer = value, true);
    }
}
