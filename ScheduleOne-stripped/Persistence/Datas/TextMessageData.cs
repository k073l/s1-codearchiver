using System;
using ScheduleOne.Messaging;

namespace ScheduleOne.Persistence.Datas;
[Serializable]
public class TextMessageData
{
    public ResolvableText ResolvableText;
    public int Sender;
    public int MessageID;
    public bool EndOfChain;
    [Obsolete]
    public string Text;
    public TextMessageData(ResolvableText text, Message.ESenderType sender, int messageID, bool endOfChain);
    public TextMessageData();
}