using System.Collections.Generic;
using System.Linq;
using ScheduleOne.Management;
using ScheduleOne.Management.UI;
using ScheduleOne.UI.Tooltips;
using UnityEngine;

namespace ScheduleOne.UI.Management;
public class BotanistConfigPanel : ConfigPanel
{
    [Header("References")]
    public ObjectFieldUI BedUI;
    public ObjectFieldUI SuppliesUI;
    public ObjectListFieldUI PotsUI;
    [SerializeField]
    private Tooltip _assignableTypesTooltip;
    protected override void BindInternal(List<EntityConfiguration> configs);
}