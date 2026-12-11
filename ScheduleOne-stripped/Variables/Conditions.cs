using System;
using ScheduleOne.Quests;
using UnityEngine;

namespace ScheduleOne.Variables;
[Serializable]
public class Conditions
{
    public enum EEvaluationType
    {
        And,
        Or
    }

    [Serializable]
    public class QuestStateCondition
    {
        public Quest Quest;
        public EQuestState RequiredState;
        public bool Evaluate();
        public bool Validate();
    }

    [Serializable]
    public class QuestEntryStateCondition
    {
        public QuestEntry Quest;
        public EQuestState RequiredState;
        public bool Evaluate();
        public bool Validate();
    }

    public EEvaluationType EvaluationType;
    public Condition[] ConditionList;
    public QuestCondition[] QuestConditionList;
    public QuestStateCondition[] QuestStateConditionList;
    public QuestEntryStateCondition[] QuestEntryStateConditionList;
    private static int Count<T>(T[] list);
    public bool Evaluate();
    public bool Validate();
}