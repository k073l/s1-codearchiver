using System;
using ScheduleOne.Core.Localization;
using ScheduleOne.Product;
using ScheduleOne.UI.Phone;
using UnityEngine;
using UnityEngine.Serialization;

namespace ScheduleOne.NPCs.Framework;
[Serializable]
public class SupplierNPCData : NPCData
{
    [Header("Supplier Data")]
    public float MinimumDeaddropOrderLimit;
    public float MaximumDeaddropOrderLimit;
    public PhoneShopInterface.Listing[] DeliveryShopListings;
    public EDrugType SuppliesType;
    [Header("Localization")]
    [SerializeField]
    private LocalizableString _unlockHint;
    [TextArea(3, 10)]
    [Obsolete]
    [FormerlySerializedAs("SupplierRecommendMessage")]
    [SerializeField]
    private string _legacyRecommendMessage;
    [TextArea(3, 10)]
    [Obsolete]
    [FormerlySerializedAs("SupplierUnlockHint")]
    [SerializeField]
    private string _legacyUnlockHint;
    public string UnlockHint => _unlockHint.Value;

    public override NPCData GetDeepCopy();
    private void PopulateSupplierData(SupplierNPCData data);
}