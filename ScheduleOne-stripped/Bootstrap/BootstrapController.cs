using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace ScheduleOne.Bootstrap;
public class BootstrapController : MonoBehaviour
{
    [SerializeField]
    private const string _mainMenuSceneName;
    [SerializeField]
    private UnityEvent _onBootstrapReady;
    public static bool IsReady { get; private set; }

    public static event Action OnBootstrapReady;
    private IEnumerator Start();
    private bool Ready();
    public static void WhenReady(Action callback);
}