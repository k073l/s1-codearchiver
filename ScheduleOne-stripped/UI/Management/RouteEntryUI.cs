using System;
using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.EntityFramework;
using ScheduleOne.Management;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.UI.Management;
public class RouteEntryUI : MonoBehaviour
{
    [Header("References")]
    public Image SourceIcon;
    public TextMeshProUGUI SourceLabel;
    public Image DestinationIcon;
    public TextMeshProUGUI DestinationLabel;
    public Image FilterIcon;
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _selectSourceLocalized;
    [SerializeField]
    private LocalizedString _selectDestinationLocalized;
    [SerializeField]
    private LocalizedString _destinationAndSourceCantBeSameLocalized;
    private bool settingSource;
    private bool settingDestination;
    public AdvancedTransitRoute AssignedRoute { get; private set; }

    public event Action OnDeleteClicked;
    public void AssignRoute(AdvancedTransitRoute route);
    public void ClearRoute();
    public void RefreshUI();
    public void SourceClicked();
    public void DestinationClicked();
    public void FilterClicked();
    public void DeleteClicked();
    private bool ObjectValid(ITransitEntity obj, out string reason);
    public void ObjectsSelected(List<ITransitEntity> objs);
}