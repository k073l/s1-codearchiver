using ScheduleOne.Core.Equipping.Framework;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Serialization;

namespace ScheduleOne.Core.Items.Framework;
public abstract class BaseItemDefinition : ScriptableObject
{
    private const int DefaultStackLimit;
    [Header("General Settings")]
    [SerializeField]
    protected LocalizedString _name;
    [SerializeField]
    protected LocalizedString _description;
    [SerializeField]
    [FormerlySerializedAs("ID")]
    protected string _id;
    [SerializeField]
    [FormerlySerializedAs("Icon")]
    protected Sprite _icon;
    [Header("Inventory")]
    public EItemCategory Category;
    public int StackLimit;
    public bool UsableInFilters;
    [Header("Equipping")]
    public EquippableData EquippableData;
    [Header("Legal Status")]
    public ELegalStatus legalStatus;
    [SerializeField]
    [FormerlySerializedAs("Name")]
    [HideInInspector]
    private string _legacyName;
    [SerializeField]
    [FormerlySerializedAs("Description")]
    [HideInInspector]
    private string _legacyDescription;
    public virtual string Name { get; }
    public virtual string Description { get; }
    public string ID => _id;
    public Sprite Icon => _icon;
    public LocalizedString LocalizedStringName => _name;
    public LocalizedString LocalizedStringDescription => _description;

    public virtual void ValidateDefinition();
    public void SetLocalizedName(LocalizedString localizedName);
    public void SetLocalizedDescription(LocalizedString localizedDescription);
}