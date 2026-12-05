using System;
using FishNet.Serializing.Helping;
using ScheduleOne.Persistence.Datas;
using UnityEngine;

namespace ScheduleOne.Messaging;
[Serializable]
public class Response
{
    public bool DisableDefaultResponseBehaviour;
    [SerializeField]
    internal ResolvableText _text;
    [SerializeField]
    internal string _label;
    public ResolvableText ResolvableText => _text;
    public string Label => _label;

    [CodegenExclude]
    public event Action OnResponseChosen;
    public Response(ResolvableText text, string label, Action onChosenCallback = null);
    public Response(TextResponseData data);
    public Response();
    public string GetText(ResolverContext context);
    public void Chosen();
    public TextResponseData GetSaveData();
}