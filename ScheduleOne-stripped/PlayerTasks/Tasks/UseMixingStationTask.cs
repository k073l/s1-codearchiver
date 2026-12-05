using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.ItemFramework;
using ScheduleOne.ObjectScripts;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Product;
using ScheduleOne.StationFramework;
using ScheduleOne.Trash;
using ScheduleOne.UI.Input;
using UnityEngine;
using UnityEngine.Events;

namespace ScheduleOne.PlayerTasks.Tasks;
public class UseMixingStationTask : Task
{
    public enum EStep
    {
        CombineIngredients,
        StartMixing
    }

    private List<StationItem> items;
    private List<StationItem> mixerItems;
    private List<IngredientPiece> ingredientPieces;
    private ItemInstance[] removedIngredients;
    private Beaker Jug;
    public override string TaskId => "use_mixing_station";
    public MixingStation Station { get; private set; }
    public EStep CurrentStep { get; private set; }

    public string GetStepDescription(EStep step);
    public UseMixingStationTask(MixingStation station);
    private Beaker CreateJug();
    public override void Update();
    private void UpdateInstruction();
    private void CheckProgress();
    private void CheckStep_CombineIngredients();
    private int GetCombinedIngredients();
    private void ProgressStep();
    private void StartButtonPressed();
    public override void Success();
    private void CreateTrash();
    public override void StopTask();
}