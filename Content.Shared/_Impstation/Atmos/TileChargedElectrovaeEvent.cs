namespace Content.Shared._Impstation.Atmos;

[ByRefEvent]
public readonly record struct TileChargedElectrovaeEvent(float Intensity, float ChargedMoles);
