using ScheduleOne.DevUtilities;
using ScheduleOne.Management;
using ScheduleOne.Tools;
using UnityEngine;

namespace ScheduleOne.Interaction;
public class IUsableInteractableObject : InteractableObject
{
    [SerializeReference]
    private MonoBehaviour _iUsableMonoBehaviour;
    private IUsable _iUsable;
    protected override void Awake();
    public override void Hovered();
}