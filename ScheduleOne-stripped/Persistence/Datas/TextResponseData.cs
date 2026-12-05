using System;
using ScheduleOne.Messaging;

namespace ScheduleOne.Persistence.Datas;
[Serializable]
public class TextResponseData
{
    public ResolvableText ResolvableText;
    public string Label;
    [Obsolete]
    public string Text;
    public TextResponseData(ResolvableText text, string label);
    public TextResponseData();
}