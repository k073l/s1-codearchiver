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
using ScheduleOne.DevUtilities;
using ScheduleOne.Economy;
using ScheduleOne.Effects;
using ScheduleOne.Effects.MixMaps;
using ScheduleOne.GameTime;
using ScheduleOne.ItemFramework;
using ScheduleOne.Levelling;
using ScheduleOne.Map;
using ScheduleOne.Networking;
using ScheduleOne.NPCs;
using ScheduleOne.Persistence;
using ScheduleOne.Persistence.Datas;
using ScheduleOne.Persistence.Loaders;
using ScheduleOne.StationFramework;
using ScheduleOne.Variables;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.Serialization;

namespace ScheduleOne.Product;
public class ProductManager : NetworkSingleton<ProductManager>, IBaseSaveable, ISaveable
{
    public const int MIN_PRICE;
    public const int MAX_PRICE;
    public const int CONTRACT_RECEIPT_MAX_COUNT;
    public const int STAGGERED_REPLICATIONS_PER_SECOND;
    private const string RandomNamePhrase1Prefix;
    private const string RandomNamePhrase2Prefix;
    public static List<ProductDefinition> DiscoveredProducts;
    public static List<ProductDefinition> ListedProducts;
    public static List<ProductDefinition> FavouritedProducts;
    public List<ProductDefinition> AllProducts;
    public List<ProductDefinition> DefaultKnownProducts;
    public List<PropertyItemDefinition> ValidMixIngredients;
    [Header("Settings")]
    [SerializeField]
    private DrugTypeInfo[] _drugTypeInfos;
    [FormerlySerializedAs("SampleSuccessCurve")]
    [SerializeField]
    private AnimationCurve _sampleSuccessCurve;
    [Header("References")]
    [SerializeField]
    private Effect[] _allEffects;
    [Header("Default Products")]
    public WeedDefinition DefaultWeed;
    public CocaineDefinition DefaultCocaine;
    public MethDefinition DefaultMeth;
    public ShroomDefinition DefaultShroom;
    [Header("Mix Maps")]
    public MixerMap WeedMixMap;
    public MixerMap MethMixMap;
    public MixerMap CokeMixMap;
    public MixerMap ShroomMixMap;
    [Header("Random Mix Names")]
    [SerializeField]
    private LocalizedStringTable _defaultRandomMixNamesTable;
    [SerializeField]
    private List<Locale> _reverseRandomMixNameLocales;
    private List<ProductDefinition> _createdProducts;
    private NewMixOperation _currentMixOperation;
    private List<StationRecipe> _mixRecipes;
    private Dictionary<ProductDefinition, float> _productPrices;
    private ProductDefinition _highestValueProduct;
    private List<NetworkConnection> _productDataSentTo;
    private List<string> _productNames;
    private List<LocalizedString> _randomMixNamesPart1;
    private List<LocalizedString> _randomMixNamesPart2;
    private ProductManagerLoader loader;
    private bool NetworkInitialize___EarlyScheduleOne_002EProduct_002EProductManagerAssembly_002DCSharp_002Edll_Excuted;
    private bool NetworkInitialize__LateScheduleOne_002EProduct_002EProductManagerAssembly_002DCSharp_002Edll_Excuted;
    public static bool MethDiscovered => DiscoveredProducts.Any(default);
    public static bool CocaineDiscovered => DiscoveredProducts.Any(default);
    public static bool ShroomsDiscovered => DiscoveredProducts.Any(default);
    public static bool IsAcceptingOrders { get; private set; } = true;
    public List<ContractReceipt> ContractReceipts { get; set; } = new List<ContractReceipt>();
    public AnimationCurve SampleSuccessCurve => _sampleSuccessCurve;
    public bool IsMixingInProgress => _currentMixOperation != null;
    public bool IsMixComplete { get; private set; }
    public float TimeSinceProductListingChanged { get; private set; }
    public string SaveFolderName => "Products";
    public string SaveFileName => "Products";
    public Loader Loader => loader;
    public bool ShouldSaveUnderFolder => false;
    public List<string> LocalExtraFiles { get; set; } = new List<string>();
    public List<string> LocalExtraFolders { get; set; } = new List<string>();
    public bool HasChanged { get; set; } = true;
    public int LoadOrder { get; }

    public event Action<ProductDefinition> onProductDiscovered;
    public event Action<ProductDefinition> onProductListed;
    public event Action<ProductDefinition> onProductDelisted;
    public event Action<ProductDefinition> onProductFavourited;
    public event Action<ProductDefinition> onProductUnfavourited;
    public event Action<ContractReceipt> onContractReceiptRecorded;
    public event Action<NetworkConnection> onProductDataSentToConnection;
    public override void Awake();
    private void PopulateRandomMixNames();
    protected override void Start();
    public override void OnStartServer();
    public override void OnStartClient();
    private void Update();
    private void Clean();
    public bool HasSentProductDataToConnection(NetworkConnection conn);
    public DrugTypeInfo GetDrugTypeInfo(EDrugType type);
    protected override void OnDestroy();
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void SetMethDiscovered();
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void SetCocaineDiscovered();
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void SetShroomsDiscovered();
    [ObserversRpc(RunLocally = true)]
    [TargetRpc]
    public void RecordContractReceipt(NetworkConnection conn, ContractReceipt receipt);
    public List<ContractReceipt> GetContractReceipts(EMapRegion region, List<EContractParty> dealCompleterTypes, int maxMinsAgo);
    public virtual void InitializeSaveable();
    public MixerMap GetMixerMap(EDrugType type);
    public override void OnSpawnServer(NetworkConnection connection);
    private void OnNewDay();
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void SetProductListed(string productID, bool listed);
    [ObserversRpc(RunLocally = true)]
    [TargetRpc]
    public void SetProductListed(NetworkConnection conn, string productID, bool listed);
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void SetProductFavourited(string productID, bool listed);
    [ObserversRpc(RunLocally = true)]
    [TargetRpc]
    public void SetProductFavourited(NetworkConnection conn, string productID, bool fav);
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void DiscoverProduct(string productID);
    [ObserversRpc(RunLocally = true)]
    [TargetRpc]
    public void SetProductDiscovered(NetworkConnection conn, string productID, bool autoList);
    public void SetIsAcceptingOrder(bool accepting);
    private List<Effect> GetEffectsFromIDs(List<string> ids);
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void CreateWeed_Server(string name, string id, EDrugType type, List<string> properties, WeedAppearanceSettings appearance);
    [TargetRpc]
    [ObserversRpc(RunLocally = true)]
    private void CreateWeed(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, WeedAppearanceSettings appearance);
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void CreateCocaine_Server(string name, string id, EDrugType type, List<string> properties, CocaineAppearanceSettings appearance);
    [TargetRpc]
    [ObserversRpc(RunLocally = true)]
    private void CreateCocaine(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, CocaineAppearanceSettings appearance);
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void CreateMeth_Server(string name, string id, EDrugType type, List<string> properties, MethAppearanceSettings appearance);
    [TargetRpc]
    [ObserversRpc(RunLocally = true)]
    private void CreateMeth(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, MethAppearanceSettings appearance);
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void CreateShroom_Server(string name, string id, EDrugType type, List<string> properties, ShroomAppearanceSettings appearance);
    [TargetRpc]
    [ObserversRpc(RunLocally = true)]
    private void CreateShroom_Client(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, ShroomAppearanceSettings appearance);
    private void RefreshHighestValueProduct();
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void SendMixRecipe(string product, string mixer, string output);
    [TargetRpc]
    [ObserversRpc(RunLocally = true)]
    public void CreateMixRecipe(NetworkConnection conn, string product, string mixer, string output);
    public StationRecipe GetRecipe(string product, string mixer);
    public StationRecipe GetRecipe(List<Effect> productProperties, Effect mixerProperty);
    public ProductDefinition GetKnownProduct(EDrugType type, List<Effect> properties);
    public float GetPrice(ProductDefinition product);
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void SendPrice(string productID, float value);
    [ObserversRpc(RunLocally = true)]
    [TargetRpc]
    public void SetPrice(NetworkConnection conn, string productID, float value);
    public string GenerateUniqueName(Effect[] properties = null, EDrugType drugType = EDrugType.Marijuana);
    [ServerRpc(RequireOwnership = false, RunLocally = true)]
    public void SendMixOperation(NewMixOperation operation, bool complete);
    [ObserversRpc(RunLocally = true)]
    private void SetMixOperation(NewMixOperation operation, bool complete);
    public string FinishAndNameMix(string productID, string ingredientID, string mixName);
    public static string CreateProductIdFromName(string name);
    public static bool IsValidProductName(string mixName);
    public bool IsProductNameTaken(string mixName);
    [ObserversRpc(RunLocally = true)]
    private void FinishAndNameMix(string productID, string ingredientID, string mixName, string mixID);
    [ServerRpc(RequireOwnership = false)]
    private void SendFinishAndNameMix(string productID, string ingredientID, string mixName, string mixID);
    public static float CalculateProductValue(ProductDefinition product, float baseValue);
    public static float CalculateProductValue(float baseValue, List<Effect> properties);
    public static void CheckDiscovery(ItemInstance item);
    public virtual string GetSaveString();
    public override void NetworkInitialize___Early();
    public override void NetworkInitialize__Late();
    public override void NetworkInitializeIfDisabled();
    private void RpcWriter___Server_SetMethDiscovered_2166136261();
    public void RpcLogic___SetMethDiscovered_2166136261();
    private void RpcReader___Server_SetMethDiscovered_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Server_SetCocaineDiscovered_2166136261();
    public void RpcLogic___SetCocaineDiscovered_2166136261();
    private void RpcReader___Server_SetCocaineDiscovered_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Server_SetShroomsDiscovered_2166136261();
    public void RpcLogic___SetShroomsDiscovered_2166136261();
    private void RpcReader___Server_SetShroomsDiscovered_2166136261(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Observers_RecordContractReceipt_691682765(NetworkConnection conn, ContractReceipt receipt);
    public void RpcLogic___RecordContractReceipt_691682765(NetworkConnection conn, ContractReceipt receipt);
    private void RpcReader___Observers_RecordContractReceipt_691682765(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Target_RecordContractReceipt_691682765(NetworkConnection conn, ContractReceipt receipt);
    private void RpcReader___Target_RecordContractReceipt_691682765(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_SetProductListed_310431262(string productID, bool listed);
    public void RpcLogic___SetProductListed_310431262(string productID, bool listed);
    private void RpcReader___Server_SetProductListed_310431262(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Observers_SetProductListed_619441887(NetworkConnection conn, string productID, bool listed);
    public void RpcLogic___SetProductListed_619441887(NetworkConnection conn, string productID, bool listed);
    private void RpcReader___Observers_SetProductListed_619441887(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Target_SetProductListed_619441887(NetworkConnection conn, string productID, bool listed);
    private void RpcReader___Target_SetProductListed_619441887(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_SetProductFavourited_310431262(string productID, bool listed);
    public void RpcLogic___SetProductFavourited_310431262(string productID, bool listed);
    private void RpcReader___Server_SetProductFavourited_310431262(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Observers_SetProductFavourited_619441887(NetworkConnection conn, string productID, bool fav);
    public void RpcLogic___SetProductFavourited_619441887(NetworkConnection conn, string productID, bool fav);
    private void RpcReader___Observers_SetProductFavourited_619441887(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Target_SetProductFavourited_619441887(NetworkConnection conn, string productID, bool fav);
    private void RpcReader___Target_SetProductFavourited_619441887(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_DiscoverProduct_3615296227(string productID);
    public void RpcLogic___DiscoverProduct_3615296227(string productID);
    private void RpcReader___Server_DiscoverProduct_3615296227(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Observers_SetProductDiscovered_619441887(NetworkConnection conn, string productID, bool autoList);
    public void RpcLogic___SetProductDiscovered_619441887(NetworkConnection conn, string productID, bool autoList);
    private void RpcReader___Observers_SetProductDiscovered_619441887(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Target_SetProductDiscovered_619441887(NetworkConnection conn, string productID, bool autoList);
    private void RpcReader___Target_SetProductDiscovered_619441887(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_CreateWeed_Server_2331775230(string name, string id, EDrugType type, List<string> properties, WeedAppearanceSettings appearance);
    public void RpcLogic___CreateWeed_Server_2331775230(string name, string id, EDrugType type, List<string> properties, WeedAppearanceSettings appearance);
    private void RpcReader___Server_CreateWeed_Server_2331775230(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Target_CreateWeed_1777266891(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, WeedAppearanceSettings appearance);
    private void RpcLogic___CreateWeed_1777266891(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, WeedAppearanceSettings appearance);
    private void RpcReader___Target_CreateWeed_1777266891(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Observers_CreateWeed_1777266891(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, WeedAppearanceSettings appearance);
    private void RpcReader___Observers_CreateWeed_1777266891(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_CreateCocaine_Server_891166717(string name, string id, EDrugType type, List<string> properties, CocaineAppearanceSettings appearance);
    public void RpcLogic___CreateCocaine_Server_891166717(string name, string id, EDrugType type, List<string> properties, CocaineAppearanceSettings appearance);
    private void RpcReader___Server_CreateCocaine_Server_891166717(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Target_CreateCocaine_1327282946(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, CocaineAppearanceSettings appearance);
    private void RpcLogic___CreateCocaine_1327282946(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, CocaineAppearanceSettings appearance);
    private void RpcReader___Target_CreateCocaine_1327282946(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Observers_CreateCocaine_1327282946(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, CocaineAppearanceSettings appearance);
    private void RpcReader___Observers_CreateCocaine_1327282946(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_CreateMeth_Server_4251728555(string name, string id, EDrugType type, List<string> properties, MethAppearanceSettings appearance);
    public void RpcLogic___CreateMeth_Server_4251728555(string name, string id, EDrugType type, List<string> properties, MethAppearanceSettings appearance);
    private void RpcReader___Server_CreateMeth_Server_4251728555(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Target_CreateMeth_1869045686(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, MethAppearanceSettings appearance);
    private void RpcLogic___CreateMeth_1869045686(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, MethAppearanceSettings appearance);
    private void RpcReader___Target_CreateMeth_1869045686(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Observers_CreateMeth_1869045686(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, MethAppearanceSettings appearance);
    private void RpcReader___Observers_CreateMeth_1869045686(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_CreateShroom_Server_2261384965(string name, string id, EDrugType type, List<string> properties, ShroomAppearanceSettings appearance);
    public void RpcLogic___CreateShroom_Server_2261384965(string name, string id, EDrugType type, List<string> properties, ShroomAppearanceSettings appearance);
    private void RpcReader___Server_CreateShroom_Server_2261384965(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Target_CreateShroom_Client_812995776(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, ShroomAppearanceSettings appearance);
    private void RpcLogic___CreateShroom_Client_812995776(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, ShroomAppearanceSettings appearance);
    private void RpcReader___Target_CreateShroom_Client_812995776(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Observers_CreateShroom_Client_812995776(NetworkConnection conn, string name, string id, EDrugType type, List<string> properties, ShroomAppearanceSettings appearance);
    private void RpcReader___Observers_CreateShroom_Client_812995776(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_SendMixRecipe_852232071(string product, string mixer, string output);
    public void RpcLogic___SendMixRecipe_852232071(string product, string mixer, string output);
    private void RpcReader___Server_SendMixRecipe_852232071(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Target_CreateMixRecipe_1410895574(NetworkConnection conn, string product, string mixer, string output);
    public void RpcLogic___CreateMixRecipe_1410895574(NetworkConnection conn, string product, string mixer, string output);
    private void RpcReader___Target_CreateMixRecipe_1410895574(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Observers_CreateMixRecipe_1410895574(NetworkConnection conn, string product, string mixer, string output);
    private void RpcReader___Observers_CreateMixRecipe_1410895574(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_SendPrice_606697822(string productID, float value);
    public void RpcLogic___SendPrice_606697822(string productID, float value);
    private void RpcReader___Server_SendPrice_606697822(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Observers_SetPrice_4077118173(NetworkConnection conn, string productID, float value);
    public void RpcLogic___SetPrice_4077118173(NetworkConnection conn, string productID, float value);
    private void RpcReader___Observers_SetPrice_4077118173(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Target_SetPrice_4077118173(NetworkConnection conn, string productID, float value);
    private void RpcReader___Target_SetPrice_4077118173(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_SendMixOperation_3670976965(NewMixOperation operation, bool complete);
    public void RpcLogic___SendMixOperation_3670976965(NewMixOperation operation, bool complete);
    private void RpcReader___Server_SendMixOperation_3670976965(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Observers_SetMixOperation_3670976965(NewMixOperation operation, bool complete);
    private void RpcLogic___SetMixOperation_3670976965(NewMixOperation operation, bool complete);
    private void RpcReader___Observers_SetMixOperation_3670976965(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Observers_FinishAndNameMix_4237212381(string productID, string ingredientID, string mixName, string mixID);
    private void RpcLogic___FinishAndNameMix_4237212381(string productID, string ingredientID, string mixName, string mixID);
    private void RpcReader___Observers_FinishAndNameMix_4237212381(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Server_SendFinishAndNameMix_4237212381(string productID, string ingredientID, string mixName, string mixID);
    private void RpcLogic___SendFinishAndNameMix_4237212381(string productID, string ingredientID, string mixName, string mixID);
    private void RpcReader___Server_SendFinishAndNameMix_4237212381(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    protected override void Awake_UserLogic_ScheduleOne_002EProduct_002EProductManager_Assembly_002DCSharp_002Edll();
}