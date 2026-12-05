using System;
using System.Collections.Generic;
using ScheduleOne.Messaging;
using UnityEngine;

namespace ScheduleOne.UI.Phone.Messages;
[Serializable]
public class MessageChain
{
    [SerializeField]
    internal ResolvableText[] _messages;
    [SerializeField]
    internal Message.ESenderType _sender;
    [SerializeField]
    internal int _id;
    public ResolvableText[] Messages => _messages;
    public Message.ESenderType Sender => _sender;
    public int Id => _id;

    public MessageChain(ResolvableText[] messages, Message.ESenderType sender);
    public MessageChain(Message.ESenderType sender, params ResolvableText[] messages);
    public MessageChain();
    public List<Message> ConvertToIndividualMessages();
}