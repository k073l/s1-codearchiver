using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScheduleOne.Messaging;
public class SendableMessage
{
    public delegate bool BoolCheck(SendableMessage message);
    public delegate bool ValidityCheck(SendableMessage message, out string invalidReason);
    public BoolCheck ShouldShowCheck;
    public ValidityCheck IsValidCheck;
    public bool DisableDefaultSendBehaviour;
    private MSGConversation _conversation;
    private List<int> _sentIDs;
    public ResolvableText ResolvableText { get; private set; }

    public event Action OnSelected;
    public event Action OnSent;
    public SendableMessage(ResolvableText text, MSGConversation conversation);
    public virtual bool ShouldShow();
    public virtual bool IsValid(out string invalidReason);
    public virtual void Send(bool network, int id = -1);
    public string GetResolvedText();
}