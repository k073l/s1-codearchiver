using FishNet;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.Localization;
using ScheduleOne.Persistence;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI.MainMenu;
public class ConfirmExitScreen : MenuScreen
{
    [SerializeField]
    private TextMeshProUGUI _timeSinceSaveLabel;
    [SerializeField]
    private SmartLocalizeStringEvent _timeSinceSaveLocalizer;
    private void Update();
    public void ConfirmExit();
}