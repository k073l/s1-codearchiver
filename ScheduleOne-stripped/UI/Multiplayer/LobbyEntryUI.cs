using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI.Multiplayer;
public class LobbyEntryUI : MonoBehaviour
{
    [Header("Components")]
    [SerializeField]
    private RawImage _avatar;
    [SerializeField]
    private Image _frame;
    public RawImage Avatar => _avatar;
    public Image Frame => _frame;

    public void Awake();
}