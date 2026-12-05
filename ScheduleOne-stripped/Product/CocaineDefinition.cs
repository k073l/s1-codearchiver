using System;
using System.Collections.Generic;
using ScheduleOne.Effects;
using ScheduleOne.ItemFramework;
using ScheduleOne.Persistence.Datas;
using UnityEngine;

namespace ScheduleOne.Product;
[Serializable]
[CreateAssetMenu(fileName = "CocaineDefinition", menuName = "ScriptableObjects/Item Definitions/CocaineDefinition", order = 1)]
public class CocaineDefinition : ProductDefinition
{
    [Header("Materials")]
    public Material RockMaterial;
    public CocaineAppearanceSettings AppearanceSettings { get; private set; }

    public override ItemInstance GetDefaultInstance(int quantity = 1);
    public override void ValidateDefinition();
    public void Initialize(string name, string id, List<Effect> properties, List<EDrugType> drugTypes, CocaineAppearanceSettings _appearance);
    public override ProductData GetSaveData();
    public override void GenerateAppearanceSettings();
    private void ApplyAppearanceSettings();
    public override void DestroyRuntimeAssets();
    public static CocaineAppearanceSettings GetAppearanceSettings(List<Effect> properties);
}