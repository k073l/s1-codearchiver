using System;
using System.Collections.Generic;
using System.Linq;
using ScheduleOne.Cartel;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.Map;
using ScheduleOne.NPCs;
using ScheduleOne.UI.Relations;
using ScheduleOne.Variables;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ScheduleOne.UI.Phone.ContactsApp;
public class ContactsApp : App<ContactsApp>
{
    [Serializable]
    public class RegionUI
    {
        public EMapRegion Region;
        public Button Button;
        public RectTransform Container;
        public RectTransform ConnectionsContainer;
        public List<NPC> npcs { get; set; } = new List<NPC>();
    }

    public EMapRegion SelectedRegion;
    private Dictionary<EMapRegion, RegionUI> RegionDict;
    private static readonly Color32 EmphasisGreenColor;
    [Header("References")]
    public PinchableScrollRect ScrollRect;
    public RectTransform CirclesContainer;
    public RectTransform TutorialCirclesContainer;
    public RectTransform ConnectionsContainer;
    public RectTransform ContentRect;
    public RectTransform SelectionIndicator;
    public ContactsDetailPanel DetailPanel;
    public RegionUI[] RegionUIs;
    public RectTransform RegionSelectionContainer;
    public RectTransform RegionSelectionIndicator;
    public RectTransform InfluenceContainer;
    public Slider InfluenceSlider;
    public TextMeshProUGUI InfluenceCountLabel;
    public RectTransform UnlockRegionSliderNotch;
    [SerializeField]
    private SmartLocalizeStringEvent _cartelRegionInfluence;
    public RectTransform LowerContainer;
    public RectTransform HorizontalScrollbarRectTransform;
    public RectTransform RegionLockedContainer;
    public RectTransform RegionLocked_Rank;
    [SerializeField]
    private SmartLocalizeStringEvent _regionUnlockRankHint;
    public RectTransform RegionLocked_CartelInfluence;
    public RectTransform RegionLocked_Unavailable;
    [SerializeField]
    private SmartLocalizeStringEvent _regionUnlockInfluenceHint;
    [SerializeField]
    private SmartLocalizeStringEvent _regionUnavailableDueToTruce;
    [Header("Prefabs")]
    public GameObject ConnectionPrefab;
    [Header("Custom UI")]
    [SerializeField]
    protected UIScreen uiScreen;
    [SerializeField]
    protected UIMapPanel uiPanel;
    private List<RelationCircle> RelationCircles;
    private Coroutine contentMoveRoutine;
    private List<Tuple<NPC, NPC>> connections;
    protected override void Start();
    protected override void Update();
    private RelationCircle GetRelationCircle(string npcID);
    private void CircleClicked(RelationCircle circ);
    private void Select(RelationCircle circ);
    public void SetSelectedRegion(EMapRegion region, bool selectNPC);
    private void ZoomToRect(RectTransform rect);
    private void StopContentMove();
    public override void SetOpen(bool open);
}