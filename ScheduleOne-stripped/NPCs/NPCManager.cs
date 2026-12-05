using System;
using System.Collections.Generic;
using System.Linq;
using ScheduleOne.DevUtilities;
using ScheduleOne.Economy;
using ScheduleOne.Localization;
using ScheduleOne.Map;
using ScheduleOne.NPCs.Relation;
using ScheduleOne.Persistence;
using ScheduleOne.Persistence.Datas;
using ScheduleOne.Persistence.Loaders;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Serialization;

namespace ScheduleOne.NPCs;
public class NPCManager : NetworkSingleton<NPCManager>, IBaseSaveable, ISaveable
{
    public static List<NPC> NPCRegistry;
    [SerializeField]
    [FormerlySerializedAs("NPCWarpPoints")]
    private Transform[] _npcsWarpPoints;
    [Header("Localization")]
    [SerializeField]
    private EnumLocalizedStringReferencer<ERelationshipCategory> _relationshipCategoryNames;
    [SerializeField]
    private EnumLocalizedStringReferencer<ECustomerStandard> _customerStandardNames;
    [SerializeField]
    private EnumLocalizedStringReferencer<ENPCLabel> _npcLabelNames;
    [SerializeField]
    private LocalizedString _dealerMustBeRecommendedLocalized;
    [SerializeField]
    private LocalizedString _mustUnlockConnection;
    [Header("Prefabs")]
    public NPCPoI NPCPoIPrefab;
    public NPCPoI PotentialCustomerPoIPrefab;
    public NPCPoI PotentialDealerPoIPrefab;
    private NPCsLoader loader;
    private bool NetworkInitialize___EarlyScheduleOne_002ENPCs_002ENPCManagerAssembly_002DCSharp_002Edll_Excuted;
    private bool NetworkInitialize__LateScheduleOne_002ENPCs_002ENPCManagerAssembly_002DCSharp_002Edll_Excuted;
    public string DealerMustBeRecommendedString => _dealerMustBeRecommendedLocalized.GetLocalizedString();
    public string MustUnlockConnectionString => _mustUnlockConnection.GetLocalizedString();
    public string SaveFolderName => "NPCs";
    public string SaveFileName => "NPCs";
    public Loader Loader => loader;
    public bool ShouldSaveUnderFolder => false;
    public List<string> LocalExtraFiles { get; set; } = new List<string>();
    public List<string> LocalExtraFolders { get; set; } = new List<string>();
    public bool HasChanged { get; set; }
    public int LoadOrder { get; }

    public override void Awake();
    protected override void OnDestroy();
    public virtual void InitializeSaveable();
    public string GetRelationshipCategoryName(ERelationshipCategory category);
    public string GetCustomerStandardName(ECustomerStandard standard);
    public string GetNPCLabelName(ENPCLabel label);
    public static NPC GetNPC(string id);
    public static NPC GetClosestNPC(Vector3 point, NPC exclude = null);
    public static List<NPC> GetNPCsInRegion(EMapRegion region);
    public virtual string GetSaveString();
    public List<Transform> GetOrderedDistanceWarpPoints(Vector3 origin);
    public virtual List<string> WriteData(string parentFolderPath);
    public override void NetworkInitialize___Early();
    public override void NetworkInitialize__Late();
    public override void NetworkInitializeIfDisabled();
    protected override void Awake_UserLogic_ScheduleOne_002ENPCs_002ENPCManager_Assembly_002DCSharp_002Edll();
}