using System;
using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Dragging;
using ScheduleOne.EntityFramework;
using ScheduleOne.Localization;
using ScheduleOne.PlayerScripts;
using ScheduleOne.PlayerTasks;
using ScheduleOne.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace ScheduleOne.Interaction;
public class InteractionManager : Singleton<InteractionManager>
{
    private sealed class HitDistanceComparer : IComparer<RaycastHit>
    {
        public static readonly HitDistanceComparer Instance;
        public int Compare(RaycastHit x, RaycastHit y);
    }

    public const float RayRadius;
    public const float MaxInteractionRange;
    private const float InteractCooldown;
    private const float PickupObjectRange;
    private const float PickupObjectTime;
    [SerializeField]
    private InputActionReference _interactInput;
    [SerializeField]
    private LayerMask _interactionMask;
    [Header("Localization")]
    [SerializeField]
    private EnumLocalizedStringReferencer<EInteractionMessage> _interactionMessages;
    [SerializeField]
    private EnumLocalizedStringReferencer<EInteractionFeedback> _interactionFeedbackMessages;
    private float _timeSinceLastInteractStart;
    private BuildableItem _itemBeingDestroyed;
    private float _destroyTime;
    private const int MaxCastHits;
    private Ray _ray;
    private readonly RaycastHit[] _sphereCastHits;
    private readonly RaycastHit[] _rayCastHits;
    private int _sphereCastHitCount;
    private int _rayCastHitCount;
    private readonly List<InteractableObject> _hoverCandidates;
    private readonly Dictionary<InteractableObject, RaycastHit> _hoverCandidateHits;
    private Comparison<InteractableObject> _hoverCandidateComparison;
    public InteractableObject HoveredInteractableObject { get; protected set; }
    public InteractableObject HoveredValidInteractableObject { get; protected set; }
    public InteractableObject InteractedObject { get; protected set; }
    public LayerMask InteractionMask => _interactionMask;

    protected override void Start();
    private void OnValidate();
    protected override void OnDestroy();
    private void LoadInteractKey();
    private void FixedUpdate();
    protected virtual void Update();
    protected virtual void LateUpdate();
    public LocalizedString GetLocalizedInteractionMessage(EInteractionMessage messageType);
    public string GetLocalizedInteractionMessageString(EInteractionMessage messageType);
    public LocalizedString GetLocalizedInteractionFeedback(EInteractionFeedback feedbackType);
    public string GetLocalizedInteractionFeedbackString(EInteractionFeedback feedbackType);
    private void DoCasts();
    protected virtual void CheckHover();
    public bool IsAnythingBlockingInteraction();
    protected virtual void CheckInteraction();
    protected virtual void CheckRightClick();
    protected virtual BuildableItem GetHoveredBuildableItem();
    private int CompareHoverCandidates(InteractableObject x, InteractableObject y);
}