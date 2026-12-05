using System;
using FishNet.Object;
using ScheduleOne.Audio;
using ScheduleOne.DevUtilities;
using ScheduleOne.Gamepad;
using ScheduleOne.Growing;
using ScheduleOne.ObjectScripts;
using ScheduleOne.PlayerScripts;
using ScheduleOne.UI;
using ScheduleOne.UI.Input;
using UnityEngine;

namespace ScheduleOne.PlayerTasks;
public class HarvestMushroomBedTask : Task
{
    private AudioSourceController _soundLoop;
    private MushroomBed _mushroomBed;
    protected bool _canDrag;
    private int _harvestCount;
    private int _harvestTotal;
    public override string TaskId => "harvest_mushroom_bed";

    public HarvestMushroomBedTask(MushroomBed mushroomBed, bool canDrag, AudioSourceController soundLoopPrefab);
    public override void StopTask();
    public override void Update();
    private void UpdateInstructionText();
    protected override void UpdateCursor();
    private GrowingMushroom GetHoveredHarvestable();
}