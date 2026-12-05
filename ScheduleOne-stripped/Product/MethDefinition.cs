using System;
using System.Collections.Generic;
using ScheduleOne.Effects;
using ScheduleOne.ItemFramework;
using ScheduleOne.Persistence.Datas;
using UnityEngine;

namespace ScheduleOne.Product;
[Serializable]
[CreateAssetMenu(fileName = "MethDefinition", menuName = "ScriptableObjects/Item Definitions/MethDefinition", order = 1)]
public class MethDefinition : ProductDefinition
{
    public Material CrystalMaterial;
    [ColorUsage(true, true)]
    [SerializeField]
    public Color TintColor;
    public MethAppearanceSettings AppearanceSettings { get; private set; }

    public override ItemInstance GetDefaultInstance(int quantity = 1);
    public override void ValidateDefinition();
    public void Initialize(string name, string id, List<Effect> properties, List<EDrugType> drugTypes, MethAppearanceSettings _appearance);
    public override ProductData GetSaveData();
    public override void GenerateAppearanceSettings();
    private void ApplyAppearanceSettings();
    public override void DestroyRuntimeAssets();
    public static MethAppearanceSettings GetAppearanceSettings(List<Effect> properties);
}