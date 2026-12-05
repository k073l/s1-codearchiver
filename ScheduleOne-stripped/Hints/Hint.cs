using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Hints;
[CreateAssetMenu(fileName = "New Hint", menuName = "ScheduleOne/Hint", order = 1)]
public class Hint : ScriptableObject
{
    [SerializeField]
    private LocalizedString _hintString;
    [Header("Gamepad Settings")]
    [SerializeField]
    private bool _differentHintForGamepad;
    [SerializeField]
    private LocalizedString _hintStringGamepad;
    [Header("Display Settings")]
    [SerializeField]
    private bool _automaticallyClose;
    [SerializeField]
    [Range(0f, 60f)]
    private int _defaultDisplayDuration;
    public bool AutomaticallyClose => _automaticallyClose;
    public int DefaultDisplayDuration => _defaultDisplayDuration;

    private void OnValidate();
    public string GetHintText(bool isGamepad);
}