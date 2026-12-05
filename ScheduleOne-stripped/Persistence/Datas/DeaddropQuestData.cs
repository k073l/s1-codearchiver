using System;
using ScheduleOne.Quests;

namespace ScheduleOne.Persistence.Datas;
[Serializable]
public class DeaddropQuestData : QuestData
{
    public string DeaddropGUID;
    public DeaddropQuestData(string guid, EQuestState state, bool isTracked, bool isTimed, GameDateTimeData expiry, QuestEntryData[] entries, string deaddropGUID);
}