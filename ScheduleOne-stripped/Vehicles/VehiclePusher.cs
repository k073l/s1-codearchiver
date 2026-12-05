using ScheduleOne.DevUtilities;
using ScheduleOne.PlayerScripts;
using UnityEngine;

namespace ScheduleOne.Vehicles;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
public class VehiclePusher : MonoBehaviour
{
    private const float MinSpeedToPush;
    private const float MaxPushSpeed;
    private const float MinPushForce;
    private LandVehicle _vehicle;
    private Collider _collider;
    private void Awake();
    private void OnDestroy();
    public void SetEnabled(bool isEnabled);
    private void OnTriggerStay(Collider other);
}