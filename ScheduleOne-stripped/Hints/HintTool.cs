using ScheduleOne.DevUtilities;
using ScheduleOne.UI;
using UnityEngine;

namespace ScheduleOne.Hints;
public class HintTool : MonoBehaviour
{
    public void ShowHint_10s(string text);
    public void ShowHint_20s(string text);
    public void QueueHint_10s(string text);
    public void QueueHint_20s(string text);
    public void ShowHint(Hint hint);
}