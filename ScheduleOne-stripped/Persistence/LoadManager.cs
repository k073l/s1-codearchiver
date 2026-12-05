using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FishNet;
using FishNet.Authenticating;
using FishNet.Component.Scenes;
using FishNet.Transporting;
using FishNet.Transporting.Multipass;
using FishNet.Transporting.Tugboat;
using FishNet.Transporting.UTP;
using FishNet.Transporting.Yak;
using FishySteamworks;
using Pathfinding;
using ScheduleOne.Audio;
using ScheduleOne.DevUtilities;
using ScheduleOne.Economy;
using ScheduleOne.Money;
using ScheduleOne.Networking;
using ScheduleOne.Persistence.Datas;
using ScheduleOne.Persistence.ItemLoaders;
using ScheduleOne.Persistence.Loaders;
using ScheduleOne.Platform;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Property;
using ScheduleOne.Quests;
using ScheduleOne.Tools;
using ScheduleOne.UI;
using ScheduleOne.UI.MainMenu;
using ScheduleOne.UI.Phone;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace ScheduleOne.Persistence;
public class LoadManager : PersistentSingleton<LoadManager>
{
    private enum EAuthOutcome
    {
        Waiting,
        Success,
        Failure
    }

    public const int LOADS_PER_FRAME;
    public const bool DEBUG;
    public const float LOAD_ERROR_TIMEOUT;
    public const float NETWORK_TIMEOUT;
    private const string RelayConnectionType;
    public static List<string> LoadHistory;
    public static SaveInfo[] SaveGames;
    public static SaveInfo LastPlayedGame;
    private List<LoadRequest> loadRequests;
    public List<ItemLoader> ItemLoaders;
    public List<BuildableItemLoader> ObjectLoaders;
    public List<LegacyNPCLoader> LegacyNPCLoaders;
    public List<NPCLoader> NPCLoaders;
    public UnityEvent onPreSceneChange;
    public UnityEvent onSceneChangeDone;
    public Action<string> OnLocalSaveLoadStart;
    public UnityEvent onPreLoad;
    public UnityEvent onLoadComplete;
    public UnityEvent onSaveInfoLoaded;
    private bool _queuedPopup;
    private MainMenuPopup.EMainMenuPopupType _queuedPopupType;
    public string DefaultTutorialSaveFolder => Path.Combine(Application.streamingAssetsPath, "DefaultTutorialSave");
    public bool IsInGameScene { get; }
    public bool IsGameLoaded { get; protected set; }
    public bool IsLoading { get; protected set; }
    public float TimeSinceGameLoaded { get; protected set; }
    public bool DebugMode { get; protected set; }
    public ELoadStatus LoadStatus { get; protected set; }
    public string LoadedGameFolderPath { get; protected set; } = string.Empty;
    public SaveInfo ActiveSaveInfo { get; private set; }
    public SaveInfo StoredSaveInfo { get; private set; }

    public event Action<string> OnJoinCodeGenerated;
    public static event Action onLoadConfigurations;
    protected override void Start();
    private void OnUserSaveFolderInitialized();
    private void Bananas();
    private void InitializeItemLoaders();
    private void InitializeObjectLoaders();
    private void InitializeNPCLoaders();
    public void Update();
    public void QueueLoadRequest(LoadRequest request);
    public void DequeueLoadRequest(LoadRequest request);
    public ItemLoader GetItemLoader(string itemType);
    public BuildableItemLoader GetObjectLoader(string objectType);
    public LegacyNPCLoader GetLegacyNPCLoader(string npcType);
    public NPCLoader GetNPCLoader(string npcType);
    public void StartGame(SaveInfo info, bool useTugboat = false);
    private async Task<string> SetupUnityRelay(string connectionType);
    public void LoadTutorialAsClient();
    private void InvokeOnLoadComplete();
    public void StartWaitForHostToLoad();
    public void JoinGame(string joinCode);
    private async Task<JoinAllocation> GetRelayAsClient(string joinCode, string connectionType);
    private void StartLoadErrorAutosubmit();
    private static void CleanUp();
    public void QueueMainMenuPopup(MainMenuPopup.EMainMenuPopupType type);
    public void ExitToMenuAndLoadSave(SaveInfo saveInfo, bool stayInLobby = false);
    public void ExitToMenu(bool stayInLobby = false);
    private void ExitToMenu(SaveInfo autoLoadSave = null, bool stayInLobby = false);
    public static bool TryLoadSaveInfo(string saveFolderPath, int saveSlotIndex, out SaveInfo saveInfo, bool requireGameFile = false);
    public void RefreshSaveInfo();
}