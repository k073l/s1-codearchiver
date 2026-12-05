using System.Collections.Generic;
using UnityEngine;

namespace ScheduleOne.Vehicles;
public class VehicleRecoveryPoint : MonoBehaviour
{
    public static List<VehicleRecoveryPoint> RecoveryPoints;
    protected virtual void Awake();
    protected virtual void OnDestroy();
    public static VehicleRecoveryPoint GetClosestRecoveryPoint(Vector3 pos);
}