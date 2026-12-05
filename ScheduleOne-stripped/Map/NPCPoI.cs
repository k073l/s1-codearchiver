using ScheduleOne.NPCs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.Map;
public class NPCPoI : POI
{
    private string _subtitle;
    private Color _subtitleColor;
    private TextMeshProUGUI _subtitleLabel;
    public NPC NPC { get; private set; }

    public override void InitializeUI();
    public void SetNPC(NPC npc);
    public void SetSubtitle(string subtitle);
    public void SetSubtitle(string subtitle, Color color);
}