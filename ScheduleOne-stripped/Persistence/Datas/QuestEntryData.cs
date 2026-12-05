using System;
using ScheduleOne.Quests;

namespace ScheduleOne.Persistence.Datas;
[Serializable]
public class QuestEntryData : SaveData
{
    public EQuestState State;
    public QuestEntryData(EQuestState state);
    public QuestEntryData();
}