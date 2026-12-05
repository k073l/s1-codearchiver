using System.Collections.Generic;
using System.Linq;
using ScheduleOne.Vehicles;
using UnityEngine;

namespace ScheduleOne.DevUtilities;
[RequireComponent(typeof(Rigidbody))]
public class VehicleDetector : MonoBehaviour
{
    public const float ACTIVATION_DISTANCE_SQ;
    public List<LandVehicle> vehicles;
    public LandVehicle closestVehicle;
    private bool ignoreExit;
    public bool IgnoreNewDetections { get; protected set; }

    private void Awake();
    private void OnTriggerEnter(Collider other);
    private void OnTriggerExit(Collider other);
    private void SortVehicles();
    public void SetIgnoreNewCollisions(bool ignore);
    public bool AreAnyVehiclesOccupied();
    public void Clear();
}