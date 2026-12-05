using System.Collections;
using UnityEngine;

namespace ScheduleOne.Preferences;
internal sealed class GamePrefsRunner : MonoBehaviour
{
    private const float SaveDelaySeconds;
    private static GamePrefsRunner _instance;
    private Coroutine _pendingSave;
    private float _saveDueTime;
    [RuntimeInitializeOnLoadMethod( /*Could not decode attribute arguments.*/)]
    private static void Bootstrap();
    internal static void ScheduleSave();
    private IEnumerator SaveWhenSettled();
    private void SaveNow();
    private void OnApplicationQuit();
}