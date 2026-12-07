using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ScheduleOne;
[RequireComponent(typeof(EventSystem))]
public class EventSystemInputModeSync : MonoBehaviour
{
    private EventSystem _eventSystem;
    private void Awake();
    private void OnEnable();
    private void OnDisable();
    private void ApplyInputMode(GameInput.InputDeviceType type);
}