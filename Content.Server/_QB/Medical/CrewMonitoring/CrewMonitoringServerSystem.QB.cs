using Content.Shared.Medical.SuitSensor;

namespace Content.Server.Medical.CrewMonitoring;

public sealed partial class CrewMonitoringServerSystem
{
    public void RemoveSensorStatusByAddress(EntityUid uid, string address, CrewMonitoringServerComponent? component = null)
    {
        if (!Resolve(uid, ref component))
            return;

        component.SensorStatus.Remove(address);
    }

    public void SetSensorStatusByAddress(EntityUid uid, string address, SuitSensorStatus status, CrewMonitoringServerComponent? component = null)
    {
        if (!Resolve(uid, ref component))
            return;

        status.Timestamp = _gameTiming.CurTime;
        component.SensorStatus[address] = status;
    }
}
