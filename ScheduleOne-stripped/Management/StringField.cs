using ScheduleOne.Persistence.Datas;
using UnityEngine.Events;
using UnityEngine.Localization;

namespace ScheduleOne.Management;
public class StringField : ConfigField
{
    public UnityEvent<string> onItemChanged;
    private string _defaultValue;
    private bool _canBeNullOrEmpty;
    private LocalizedString _localizedDefaultValue;
    public string Value { get; protected set; } = string.Empty;
    public int CharacterLimit { get; protected set; } = -1;
    public string DisplayValue { get; }

    public StringField(EntityConfiguration parentConfig, string defaultValue);
    public void SetValue(string value, bool network);
    public void Configure(int characterLimit, bool canBeNullOrEmpty, LocalizedString localizedDefaultValue = null);
    public override bool IsValueDefault();
    public StringFieldData GetData();
    public void Load(StringFieldData data);
}