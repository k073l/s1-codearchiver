using System;
using ScheduleOne.EntityFramework;
using ScheduleOne.ItemFramework;
using ScheduleOne.Money;
using ScheduleOne.Storage;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Employees;
public class EmployeeHome : MonoBehaviour
{
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _wageExplanationLocalized;
    [SerializeField]
    private LocalizedString _homeTypeLocalized;
    [Header("References")]
    public GameObject Clipboard;
    public SpriteRenderer MugshotSprite;
    public TextMeshPro NameLabel;
    public StorageEntity Storage;
    [Header("Per-Employee Materials")]
    public MeshRenderer[] EmployeeSpecificMeshes;
    public Material SpecificMat_Default;
    public Material SpecificMat_Botanist;
    public Material SpecificMat_Chemist;
    public Material SpecificMat_Packager;
    public Material SpecificMat_Cleaner;
    public Employee AssignedEmployee { get; protected set; }

    public event Action<Employee> OnAssignedEmployeeChanged;
    private void Awake();
    private void Start();
    public void SetAssignedEmployee(Employee employee);
    private void UpdateStorageText();
    private void UpdateMaterial();
    public float GetCashSum();
    public void RemoveCash(float amount);
    public static bool IsBuildableEntityAValidEmployeeHome(BuildableItem obj, out string reason);
}