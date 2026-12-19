using Content.Shared.Anomaly;
using Content.Shared.Anomaly.Components;

namespace Content.Server.Anomaly;

public sealed partial class AnomalyScannerSystem
{
    public void ClearScanTarget(EntityUid scanner, AnomalyScannerComponent? scannerComp = null)
    {
        if (!Resolve(scanner, ref scannerComp))
            return;

        scannerComp.ScannedAnomaly = null;
        UpdateScannerUi(scanner, scannerComp);

        TryComp<AppearanceComponent>(scanner, out var appearanceComp);
        ResetScannerAppearance(scanner, appearanceComp);
    }

    private void ResetScannerAppearance(EntityUid scanner, AppearanceComponent? appearanceComp)
    {
        Appearance.SetData(scanner, AnomalyScannerVisuals.HasAnomaly, false, appearanceComp);
        Appearance.SetData(scanner, AnomalyScannerVisuals.AnomalyStability, AnomalyStabilityVisuals.Stable, appearanceComp);
        Appearance.SetData(scanner, AnomalyScannerVisuals.AnomalySeverity, 0, appearanceComp);
        Appearance.SetData(scanner, AnomalyScannerVisuals.AnomalyNextPulse, 0, appearanceComp);
    }
}
