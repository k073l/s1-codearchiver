using FishNet.Object;
using ScheduleOne.DevUtilities;
using ScheduleOne.Employees;
using ScheduleOne.GameTime;
using ScheduleOne.Interaction;
using ScheduleOne.Storage;
using ScheduleOne.Tools;
using ScheduleOne.UI;
using UnityEngine;

namespace ScheduleOne.ObjectScripts;
public class Bed : NetworkBehaviour
{
    private const int MinSleepTime;
    [Header("References")]
    [SerializeField]
    private InteractableObject _interactable;
    [Header("Employee Stuff (Legacy)")]
    [SerializeField]
    private EmployeeHome _employeeHome;
    [SerializeField]
    private GameObject _employeeBriefcase;
    [SerializeField]
    private StorageEntity _employeeBriefcaseStorage;
    private bool NetworkInitialize___EarlyScheduleOne_002EObjectScripts_002EBedAssembly_002DCSharp_002Edll_Excuted;
    private bool NetworkInitialize__LateScheduleOne_002EObjectScripts_002EBedAssembly_002DCSharp_002Edll_Excuted;
    public Employee AssignedEmployee { get; }

    private void Start();
    public void Hovered();
    public void Interacted();
    private bool CanSleep(out string noSleepReason);
    private void OnAssignedEmployeeChanged(Employee newEmployee);
    public override void NetworkInitialize___Early();
    public override void NetworkInitialize__Late();
    public override void NetworkInitializeIfDisabled();
    public override void Awake();
}