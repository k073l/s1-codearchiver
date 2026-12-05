using System;
using System.Collections.Generic;
using System.Linq;
using ScheduleOne.Audio;
using ScheduleOne.Core;
using ScheduleOne.Core.Localization;
using ScheduleOne.DevUtilities;
using ScheduleOne.Doors;
using ScheduleOne.NPCs;
using ScheduleOne.PlayerScripts;
using UnityEngine;
using UnityEngine.Serialization;

namespace ScheduleOne.Map;
[DisallowMultipleComponent]
public class NPCEnterableBuilding : MonoBehaviour, IGUIDRegisterable
{
    private const float MaximumDistanceToPlayDoorSound;
    [Header("Settings")]
    [SerializeField]
    protected LocalizableString _localizedName;
    [SerializeField]
    protected string BakedGUID;
    [SerializeField]
    protected bool _visibleOnMapApp;
    [Conditional("_visibleOnMapApp", false)]
    [SerializeField]
    protected Transform _optionalMapLabelLocation;
    [Header("References")]
    public StaticDoor[] Doors;
    private List<NPC> _occupants;
    [Obsolete]
    [HideInInspector]
    [SerializeField]
    [FormerlySerializedAs("BuildingName")]
    protected string _legacyName;
    public Guid GUID { get; protected set; }
    public int OccupantCount => _occupants.Count;
    public string Name => _localizedName?.Value;

    public event Action<NPC> OnNPCEnteredBuilding;
    public event Action<NPC> OnNPCExitedBuilding;
    protected virtual void Awake();
    public void SetGUID(Guid guid);
    public virtual void NPCEnteredBuilding(NPC npc, StaticDoor door);
    public virtual void NPCExitedBuilding(NPC npc, StaticDoor door);
    [Button]
    public void GetDoors();
    public List<NPC> GetSummonableNPCs();
    public StaticDoor GetClosestDoor(Vector3 pos, bool useableOnly);
    public List<NPC> GetOccupants();
}