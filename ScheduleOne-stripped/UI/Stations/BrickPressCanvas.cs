using System;
using ScheduleOne.Localization;
using ScheduleOne.ObjectScripts;
using ScheduleOne.PlayerTasks;
using ScheduleOne.Product;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ScheduleOne.UI.Stations;
public class BrickPressCanvas : StationInterface<BrickPressCanvas>
{
    private enum EBrickPressString
    {
        InsertProduct,
        OutputSlotIsFull,
        ItemWontFitInOutputSlot
    }

    private const int BrickQuantity;
    [Header("References")]
    public ItemSlotUI[] ProductSlotUIs;
    public ItemSlotUI OutputSlotUI;
    public TextMeshProUGUI InstructionLabel;
    public Button BeginButton;
    [Header("Localization")]
    [SerializeField]
    private EnumLocalizedStringReferencer<EBrickPressString> _localizedStrings;
    public BrickPress Press { get; protected set; }

    protected override void Awake();
    protected virtual void Update();
    private void UpdateUI();
    public void Open(BrickPress press);
    public void Close();
    public void BeginButtonPressed();
    private void BeginTask(ProductItemInstance product);
}