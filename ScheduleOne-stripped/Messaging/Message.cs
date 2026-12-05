using System;
using ScheduleOne.NPCs;
using ScheduleOne.Persistence.Datas;
using UnityEngine;

namespace ScheduleOne.Messaging;
[Serializable]
public class Message
{
    public enum ESenderType
    {
        Player,
        Other
    }

    [SerializeField]
    internal ResolvableText _resolvableText;
    [SerializeField]
    internal ESenderType _sender;
    [SerializeField]
    internal int _id;
    [SerializeField]
    internal bool _endOfGroup;
    public ESenderType Sender => _sender;
    public int Id => _id;
    public bool EndOfGroup => _endOfGroup;

    public Message();
    public Message(ResolvableText text, ESenderType sender);
    public void SetEndOfGroup(bool endOfGroup);
    [Obsolete]
    public Message(string _text, ESenderType _type, bool endOfGroup = false);
    public static Message CreateFromNPCDialogueKey(NPC npc, string dialogueKey);
    public Message(TextMessageData data);
    public string GetText(ResolverContext context);
    public TextMessageData GetSaveData();
}