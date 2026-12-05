using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScheduleOne.Messaging;
[Serializable]
public class ResolvableText
{
    [Serializable]
    internal class NamedArg
    {
        public string Name;
        public ResolvableArg Value;
    }

    [SerializeField]
    internal ResolvableArg _template;
    [SerializeField]
    internal List<NamedArg> _replacements;
    [SerializeField]
    internal List<ResolvableArg> _appends;
    public ResolvableText();
    public ResolvableText(ResolvableArg template);
    public void Replace(string phraseToReplace, ResolvableArg replacement);
    public void Append(ResolvableArg arg);
    public string Resolve(ResolverContext context);
    public bool IsEmpty();
}