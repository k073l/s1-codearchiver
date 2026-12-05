using System;

namespace ScheduleOne.Messaging;
[Serializable]
public class ResolvableArg
{
    public EResolverType Type;
    public string[] Strings;
    public int[] Ints;
    public ResolvableArg();
    public ResolvableArg(EResolverType type, string[] strings = null, int[] ints = null);
    public ResolvableArg(EResolverType type, string text);
    public ResolvableArg(EResolverType type, int number);
    public string Resolve(ResolverContext context);
    public string GetString(int i);
    public int GetInt(int i, int fallback = 0);
}