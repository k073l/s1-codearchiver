using ScheduleOne.Interaction;
using UnityEngine;

namespace ScheduleOne.Storage;
public class StorageEntityInteractable : InteractableObject
{
    private StorageEntity StorageEntity;
    protected override void Awake();
    protected override void Start();
    public override void Hovered();
    public override void StartInteract();
}