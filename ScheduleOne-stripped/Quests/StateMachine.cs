using System;
using ScheduleOne.DevUtilities;
using ScheduleOne.Persistence;
using UnityEngine;
using UnityEngine.Events;

namespace ScheduleOne.Quests;
public class StateMachine : MonoBehaviour
{
    public static Action OnStateChange;
    private static bool stateChanged;
    private void Start();
    private void OnDestroy();
    private void Update();
    private void Clean();
    public static void ChangeState();
}