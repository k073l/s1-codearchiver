using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Management;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Property;
using ScheduleOne.UI.Input;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Rendering.Universal;

namespace ScheduleOne.UI.Management;
public class ManagementWorldspaceCanvas : Singleton<ManagementWorldspaceCanvas>
{
    public const float VISIBILITY_RANGE;
    public const float PROPERTY_CANVAS_RANGE;
    [Header("References")]
    public Canvas Canvas;
    public AnimationCurve ScaleCurve;
    public TransitLineVisuals TransitRouteVisualsPrefab;
    [SerializeField]
    private InputPromptsData InteractInputPrompt;
    [SerializeField]
    private URPOutlineFeature _outlineFeature;
    [Header("Settings")]
    public LayerMask ObjectSelectionLayerMask;
    public Color HoveredOutlineColor;
    public Color SelectedOutlineColor;
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _manageEntityLocalized;
    private List<IConfigurable> ShownConfigurables;
    public IConfigurable HoveredConfigurable;
    private IConfigurable OutlinedConfigurable;
    private bool _isPromptActive;
    private string _currentPromptMessage;
    public List<IConfigurable> SelectedConfigurables;
    public bool IsOpen { get; protected set; }
    public ScheduleOne.Property.Property CurrentProperty { get; private set; }

    protected override void Start();
    public void Open();
    public void Close(bool preserveSelection = false);
    private void Update();
    private void UpdateInputPrompt();
    private void UpdateUIs();
    private void LateUpdate();
    private void UpdateSelection();
    private void AddToSelection(IConfigurable config);
    private void RemoveFromSelection(IConfigurable config);
    private void ClearSelection();
    private void RemoveNullConfigurables();
    private IConfigurable GetHoveredConfigurable();
    private List<IConfigurable> GetConfigurablesToShow();
    public void ShowCrosshairPrompt(string message);
    private void SetCrosshairPromptMessage(string message);
    public void HideCrosshairPrompt();
}