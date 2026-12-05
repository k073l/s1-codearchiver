using System.IO;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.Money;
using ScheduleOne.Persistence;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI.MainMenu;
public class ImportScreen : MenuScreen
{
    [Header("References")]
    public GameObject MainContainer;
    public GameObject FailContainer;
    public Button ConfirmButton;
    public TextMeshProUGUI OrganisationNameLabel;
    public TextMeshProUGUI NetworthLabel;
    public TextMeshProUGUI VersionLabel;
    public TextMeshProUGUI WarningLabel;
    [SerializeField]
    private SmartLocalizeStringEvent _overwriteWarning;
    private int slotToOverwrite;
    private SaveInfo saveInfo;
    public void Initialize(int _slotToOverwrite, MenuScreen previousScreen);
    public void Cancel();
    public void Confirm();
    private static void CopyFilesRecursively(string sourcePath, string targetPath);
}