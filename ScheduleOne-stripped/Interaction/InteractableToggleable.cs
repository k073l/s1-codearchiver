using ScheduleOne.Localization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

namespace ScheduleOne.Interaction;
public class InteractableToggleable : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField]
    private LocalizedString _activateMessage;
    [SerializeField]
    private LocalizedString _deactivateMessage;
    [SerializeField]
    private float CoolDown;
    [Header("References")]
    [SerializeField]
    private InteractableObject IntObj;
    public UnityEvent onToggle;
    public UnityEvent onActivate;
    public UnityEvent onDeactivate;
    private float lastActivated;
    public bool IsActivated { get; private set; }

    public void Start();
    public void Hovered();
    public void Interacted();
    public void Toggle();
    public void SetState(bool activated);
    public void PoliceDetected();
}