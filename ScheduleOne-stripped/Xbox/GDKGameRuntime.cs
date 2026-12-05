using System.Threading;
using System.Threading.Tasks;
using Unity.XGamingRuntime;
using Unity.XGamingRuntime.Interop;
using UnityEngine;

namespace ScheduleOne.Xbox;
public class GDKGameRuntime : MonoBehaviour
{
    private CancellationTokenSource m_CancellationTokenSource;
    public static string GameConfigSandbox { get; private set; } = "TQMMMG.0";
    public static string GameConfigScid { get; private set; } = "00000000-0000-0000-0000-0000FFFFFFFF";
    public static string GameConfigTitleId { get; private set; } = "FFFFFFFF";
    public static bool Initialized { get; private set; }
    public static GDKGameRuntime Instance { get; private set; }

    public static bool TryInitialize();
    private void Awake();
    private async void Start();
    private void OnApplicationQuit();
    private static bool InitializeOrDestroyInstance(GDKGameRuntime newInstance);
    private static bool InitializeRuntime(bool forceInitialization = false);
    private static int InitializeGamingRuntime(bool forceInitialization = false);
    private static bool InitializeXboxLive(string scid);
    private static async Task DispatchTaskQueue(CancellationToken token);
}