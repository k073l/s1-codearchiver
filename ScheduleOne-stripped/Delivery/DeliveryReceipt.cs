using System;
using ScheduleOne.DevUtilities;
using ScheduleOne.UI.Shop;
using UnityEngine;

namespace ScheduleOne.Delivery;
[Serializable]
public class DeliveryReceipt
{
    public string DeliveryID;
    public string ShopCode;
    public string DestinationCode;
    public int LoadingDockIndex;
    public StringIntPair[] Items;
    [Obsolete]
    [SerializeField]
    private string StoreName;
    public DeliveryReceipt(string deliveryID, string shopCode, string destinationCode, int loadingDockIndex, StringIntPair[] items);
    public DeliveryReceipt();
    public void ConvertLegacyName();
}