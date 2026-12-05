using System;
using ScheduleOne.Quests;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Serialization;

namespace ScheduleOne.ScriptableObjects;
[Serializable]
[CreateAssetMenu(fileName = "PhoneCallData", menuName = "ScriptableObjects/PhoneCallData", order = 1)]
public class PhoneCallData : ScriptableObject
{
    [Serializable]
    public class Stage
    {
        [SerializeField]
        [HideInInspector]
        [FormerlySerializedAs("Text")]
        private string _text;
        public LocalizedString LocalizedText;
        [Header("Triggers")]
        public SystemTrigger[] OnStartTriggers;
        public SystemTrigger[] OnDoneTriggers;
        public void OnStageStart();
        public void OnStageEnd();
    }

    [SerializeField]
    private string _phoneCallId;
    public CallerID CallerID;
    public Stage[] Stages;
    public UnityEvent onCallCompleted;
    public void Completed();
}