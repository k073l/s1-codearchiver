using System;
using System.Collections.Generic;
using System.Linq;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Serializing.Generated;
using FishNet.Transporting;
using ScheduleOne.Core.Avatar;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.Property;
using ScheduleOne.Quests;
using ScheduleOne.Variables;
using ScheduleOne.VoiceOver;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using UnityEngine.SceneManagement;

namespace ScheduleOne.Employees;
public class EmployeeManager : NetworkSingleton<EmployeeManager>
{
    [Serializable]
    public class EmployeeAppearance
    {
        public NakedAppearanceObject AppearanceObject;
        public Sprite Mugshot;
    }

    protected const float MaleEmployeeChance;
    protected const string MaleFirstNamesPrefix;
    protected const string FemaleFirstNamesPrefix;
    protected const string LastNamesPrefix;
    public List<Employee> AllEmployees;
    public Quest_Employees[] EmployeeQuests;
    [Header("Prefabs")]
    public Botanist BotanistPrefab;
    public Packager PackagerPrefab;
    public Chemist ChemistPrefab;
    public Cleaner CleanerPrefab;
    [Header("Appearances")]
    public List<EmployeeAppearance> MaleAppearances;
    public List<EmployeeAppearance> FemaleAppearances;
    [Header("Voices")]
    public VODatabase[] MaleVoices;
    public VODatabase[] FemaleVoices;
    [Header("Localization")]
    [SerializeField]
    private LocalizedStringTable _randomNamesTable;
    [SerializeField]
    private EnumLocalizedStringReferencer<EWorkIssue> _workIssueStrings;
    [SerializeField]
    private EnumLocalizedStringReferencer<EWorkIssueFix> _workIssueFixStrings;
    private List<string> takenNames;
    private List<int> takenMaleAppearances;
    private List<int> takenFemaleAppearances;
    private List<LocalizedString> _randomMaleNames;
    private List<LocalizedString> _randomFemaleNames;
    private List<LocalizedString> _randomLastNames;
    private bool NetworkInitialize___EarlyScheduleOne_002EEmployees_002EEmployeeManagerAssembly_002DCSharp_002Edll_Excuted;
    private bool NetworkInitialize__LateScheduleOne_002EEmployees_002EEmployeeManagerAssembly_002DCSharp_002Edll_Excuted;
    public override void Awake();
    private void PopulateRandomNames();
    public void CreateNewEmployee(ScheduleOne.Property.Property property, EEmployeeType type);
    [ServerRpc(RequireOwnership = false)]
    public void CreateEmployee(ScheduleOne.Property.Property property, EEmployeeType type, string firstName, string lastName, string id, bool male, int appearanceIndex, Vector3 position, Quaternion rotation, string guid = "");
    public Employee CreateEmployee_Server(ScheduleOne.Property.Property property, EEmployeeType type, string firstName, string lastName, string id, bool male, int appearanceIndex, Vector3 position, Quaternion rotation, string guid);
    private bool IsPositionValid(Vector3 position);
    private bool IsRotationValid(Quaternion rotation);
    private bool IsFloatValid(float value);
    public void RegisterName(string name);
    public void RegisterAppearance(bool male, int index);
    public void GenerateRandomName(bool male, out string firstName, out string lastName);
    public EmployeeAppearance GetAppearance(bool male, int index);
    public VODatabase GetVoice(bool male, int index);
    public void GetRandomAppearance(bool male, out int index, out NakedAppearanceObject appearance);
    public Employee GetEmployeePrefab(EEmployeeType type);
    public List<Employee> GetEmployeesByType(EEmployeeType type);
    public string GetWorkIssueString(EWorkIssue issue);
    public string GetWorkIssueFixString(EWorkIssueFix fix);
    public override void NetworkInitialize___Early();
    public override void NetworkInitialize__Late();
    public override void NetworkInitializeIfDisabled();
    private void RpcWriter___Server_CreateEmployee_311954683(ScheduleOne.Property.Property property, EEmployeeType type, string firstName, string lastName, string id, bool male, int appearanceIndex, Vector3 position, Quaternion rotation, string guid = "");
    public void RpcLogic___CreateEmployee_311954683(ScheduleOne.Property.Property property, EEmployeeType type, string firstName, string lastName, string id, bool male, int appearanceIndex, Vector3 position, Quaternion rotation, string guid = "");
    private void RpcReader___Server_CreateEmployee_311954683(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    protected override void Awake_UserLogic_ScheduleOne_002EEmployees_002EEmployeeManager_Assembly_002DCSharp_002Edll();
}