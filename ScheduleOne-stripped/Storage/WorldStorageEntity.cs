using System;
using System.Collections.Generic;
using ScheduleOne.Core;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.Persistence.Datas;
using UnityEngine;

namespace ScheduleOne.Storage;
public class WorldStorageEntity : StorageEntity, IGUIDRegisterable
{
    public static List<WorldStorageEntity> All;
    [SerializeField]
    protected string BakedGUID;
    public GameDateTime LastContentChangeTime;
    private bool NetworkInitialize___EarlyScheduleOne_002EStorage_002EWorldStorageEntityAssembly_002DCSharp_002Edll_Excuted;
    private bool NetworkInitialize__LateScheduleOne_002EStorage_002EWorldStorageEntityAssembly_002DCSharp_002Edll_Excuted;
    public Guid GUID { get; protected set; }

    [Button]
    public void RegenerateGUID();
    public override void Awake();
    protected override void OnDestroy();
    public void SetGUID(Guid guid);
    public virtual bool ShouldSave();
    public WorldStorageEntityData GetSaveData();
    public virtual void Load(WorldStorageEntityData data);
    protected override void ContentsChanged();
    public override void NetworkInitialize___Early();
    public override void NetworkInitialize__Late();
    public override void NetworkInitializeIfDisabled();
    protected override void Awake_UserLogic_ScheduleOne_002EStorage_002EWorldStorageEntity_Assembly_002DCSharp_002Edll();
}