using System;
using System.Collections.Generic;
using System.Linq;
using FishNet;
using FishNet.Object;
using ScheduleOne.DevUtilities;
using ScheduleOne.Economy;
using ScheduleOne.GameTime;
using ScheduleOne.ItemFramework;
using ScheduleOne.Money;
using ScheduleOne.NPCs;
using ScheduleOne.Persistence.Datas;
using ScheduleOne.Product;
using ScheduleOne.Variables;
using UnityEngine;

namespace ScheduleOne.Quests;
public class Contract : Quest
{
    public class BonusPayment
    {
        public enum EType
        {
            Curfew,
            Generosity,
            ExceededQuality,
            QuickDelivery,
            Rainy
        }

        public EType Type;
        public float Amount;
        public BonusPayment(EType type, float amount);
    }

    public const int DefaultExpiryTime;
    public const float ExcessProductsMatchSumMultiplier;
    public static List<Contract> Contracts;
    private bool _completedContractsIncremented;
    public NetworkObject Customer { get; protected set; }
    public Dealer Dealer { get; protected set; }
    public float Payment { get; protected set; }
    public ProductList ProductList { get; private set; }
    public DeliveryLocation DeliveryLocation { get; private set; }
    public QuestWindowConfig DeliveryWindow { get; private set; }
    public GameDateTime AcceptTime { get; protected set; }

    protected override void Start();
    public virtual void InitializeContract(QuestEntryData[] entries, string guid, Customer customer, float payment, ProductList products, string deliveryLocationGUID, QuestWindowConfig deliveryWindow, int pickupScheduleIndex, GameDateTime acceptTime);
    public virtual void SilentlyInitializeContract(QuestEntryData[] entries, string guid, Customer customer, float payment, ProductList products, string deliveryLocationGUID, QuestWindowConfig deliveryWindow, int pickupScheduleIndex, GameDateTime acceptTime);
    protected override void OnUncappedMinPass();
    private void OnDestroy();
    protected override bool ShouldQuestShowUI();
    private void UpdateTiming();
    public void UpdatePoI();
    public override void End();
    public override void Complete(bool network = true);
    public override void Expire(bool network = true);
    public override void Fail(bool network = true);
    public void SetDealer(Dealer dealer);
    public virtual void SubmitPayment(float bonusTotal);
    protected override bool ShouldShowJournalEntry();
    protected override bool CanExpire();
    public bool DoesProductListMatchSpecified(List<ItemInstance> items, bool enforceQuality);
    public float GetProductListMatch(List<ProductItemInstance> items, out int matchedProductCount);
    public float GetProductListMatch(List<ItemInstance> items, out int matchedProductCount);
    private Dictionary<ProductItemInstance, float> GetDescendingMatchRatings(ProductList.Entry requestedItem, List<ItemInstance> providedItems);
    public override SaveData GetSaveData();
}