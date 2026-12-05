using UnityEngine;

namespace ScheduleOne.UI.Management;
public class ClipboardScreen : MonoBehaviour
{
    [Header("References")]
    public RectTransform Container;
    [Header("Settings")]
    public bool OpenOnStart;
    public bool UseExitListener;
    public int ExitActionPriority;
    public bool IsOpen { get; protected set; }

    protected virtual void Start();
    private void Exit(ExitAction exitAction);
    public virtual void Open();
    public virtual void Close();
}