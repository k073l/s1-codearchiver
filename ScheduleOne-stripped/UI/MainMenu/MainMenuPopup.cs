using System.Linq;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI.MainMenu;
public class MainMenuPopup : Singleton<MainMenuPopup>
{
    public enum EMainMenuPopupType
    {
        HostLeftGame
    }

    public class Data
    {
        public string Title;
        public string Description;
        public bool IsBad;
        public Data(string title, string description, bool isBad);
    }

    private static readonly EMainMenuPopupType[] BadPopupTypes;
    public MenuScreen Screen;
    public TextMeshProUGUI Title;
    public TextMeshProUGUI Description;
    [SerializeField]
    private EnumLocalizedStringReferencer<EMainMenuPopupType> _localizedTitles;
    [SerializeField]
    private EnumLocalizedStringReferencer<EMainMenuPopupType> _localizedDescriptions;
    protected override void Awake();
    public void Open(Data data);
    public void Open(EMainMenuPopupType type);
    public void Open(string title, string description, bool isBad);
}