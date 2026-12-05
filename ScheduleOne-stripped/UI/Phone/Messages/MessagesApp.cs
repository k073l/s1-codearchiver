using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ScheduleOne.Audio;
using ScheduleOne.DevUtilities;
using ScheduleOne.Messaging;
using ScheduleOne.Persistence;
using ScheduleOne.UI.Tooltips;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.UI.Phone.Messages;
public class MessagesApp : App<MessagesApp>
{
    [Serializable]
    public class CategoryInfo
    {
        public EConversationCategory Category;
        [SerializeField]
        private LocalizedString _localizedName;
        public string TagLabel;
        public Color Color;
        public string Name => _localizedName.GetLocalizedString();
    }

    public static List<MSGConversation> Conversations;
    public static List<MSGConversation> ActiveConversations;
    public List<CategoryInfo> categoryInfos;
    [Header("References")]
    [SerializeField]
    protected RectTransform conversationEntryContainer;
    [SerializeField]
    protected RectTransform conversationContainer;
    public GameObject homePage;
    public GameObject dialoguePage;
    public TextMeshProUGUI dialoguePageNameText;
    public RectTransform relationshipContainer;
    public Scrollbar relationshipScrollbar;
    public Tooltip relationshipTooltip;
    public RectTransform debtContainer;
    public TextMeshProUGUI debtLabel;
    public RectTransform standardsContainer;
    public Image standardsStar;
    public Tooltip standardsTooltip;
    public RectTransform iconContainerRect;
    public Image iconImage;
    public Sprite BlankAvatarSprite;
    public DealWindowSelector DealWindowSelector;
    public PhoneShopInterface PhoneShopInterface;
    public CounterofferInterface CounterofferInterface;
    public RectTransform ClearFilterButton;
    public Button[] CategoryButtons;
    public AudioSourceController MessageReceivedSound;
    public AudioSourceController MessageSentSound;
    public ConfirmationPopup ConfirmationPopup;
    [Header("Prefabs")]
    [SerializeField]
    protected GameObject conversationEntryPrefab;
    [SerializeField]
    protected GameObject conversationContainerPrefab;
    public GameObject messageBubblePrefab;
    public List<MSGConversation> unreadConversations;
    [Header("Custom UI")]
    public UIScreen mainMessagesUIScreen;
    public UIPanel mainMessagesUIPanel;
    public UIScreen dialogueMainUIScreen;
    public MSGConversation currentConversation { get; private set; }

    protected override void Start();
    protected override void OnDestroy();
    protected override void Update();
    private void Loaded();
    private void Clean();
    public void CreateConversationUI(MSGConversation conversation, out RectTransform entry, out RectTransform container);
    public void RepositionEntries();
    public void ReturnButtonClicked();
    public void RefreshNotifications();
    protected override void OnExit(ExitAction exit);
    public void SetCurrentConversation(MSGConversation conversation);
    public CategoryInfo GetCategoryInfo(EConversationCategory category);
    public void FilterByCategory(int category);
    public void ClearFilter();
    public override void SetOpen(bool open);
    protected override void OnPhoneOpened();
    private void SelectMessageSelectable();
    private IEnumerator DelaySelectCurrentSelectedSelectable();
    private IEnumerator DelaySelect();
    public void SelectDialogueUIPanel(UIPanel uIPanel);
    private IEnumerator DelaySelectDialogueUIPanel(UIPanel uIPanel);
}