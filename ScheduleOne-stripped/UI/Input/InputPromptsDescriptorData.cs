using System.Collections.Generic;
using ScheduleOne.Core.Localization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace ScheduleOne.UI.Input;
[CreateAssetMenu(fileName = "InputPromptsData", menuName = "ScheduleOne/Input/Input Descriptor Data", order = 1)]
public class InputPromptsDescriptorData : ScriptableObject
{
    public enum EActionType
    {
        Press,
        Hold
    }

    [Header("Properties")]
    public Color DisplayColor;
    public List<InputActionReference> Actions;
    [SerializeField]
    private EActionType _actionType;
    [SerializeField]
    private LocalizableString _displayName;
    [FormerlySerializedAs("DisplayName")]
    [HideInInspector]
    [SerializeField]
    private string _legacyDisplayName;
    public string DisplayName => _displayName.Value;

    private void OnValidate();
}