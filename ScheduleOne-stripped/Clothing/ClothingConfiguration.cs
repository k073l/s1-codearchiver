using System;
using System.Collections.Generic;
using ScheduleOne.Configuration;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace ScheduleOne.Clothing;
[CreateAssetMenu(fileName = "ClothingConfiguration", menuName = "ScheduleOne/Configurations/Clothing Configuration")]
public class ClothingConfiguration : Configuration<ClothingSettings>
{
    [Serializable]
    public struct ColorData
    {
        public EClothingColor ColorType;
        public Color ActualColor;
        public Color LabelColor;
        public bool IsNull();
    }

    [Serializable]
    public struct ClothingSlotData
    {
        public EClothingSlot Slot;
        [SerializeField]
        private LocalizedString _localizedName;
        public Sprite Icon;
        public string Name => _localizedName.GetLocalizedString();

        public bool IsNull();
    }

    [SerializeField]
    protected List<ColorData> _colorData;
    [SerializeField]
    protected List<ClothingSlotData> _slotData;
    [SerializeField]
    protected LocalizedStringTable _clothingColorNames;
    public override void ValidateConfiguration();
    public ColorData GetColorData(EClothingColor color);
    public ClothingSlotData GetSlotData(EClothingSlot slot);
    public string GetLocalizedColorName(EClothingColor color);
}