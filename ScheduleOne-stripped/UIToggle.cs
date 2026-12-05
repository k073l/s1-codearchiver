using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace ScheduleOne;
public class UIToggle : UIOption
{
    [SerializeField]
    private TextMeshProUGUI buttonText;
    [SerializeField]
    private Image toggleImage;
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _onLocalized;
    [SerializeField]
    private LocalizedString _offLocalized;
    public UnityEvent<bool> OnChanged;
    private bool state;
    protected override void Awake();
    private void OnDestroy();
    protected override void OnUpdate();
    public void SetState(bool state);
    public void SetStateWithoutNotify(bool state);
    private void SetStateInternal(bool state);
    private void SetButtonState(bool state);
    private void OnSelectedLocaleChanged(Locale locale);
    private void RefreshButtonText();
}