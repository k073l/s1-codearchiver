using System.Collections.Generic;
using UnityEngine;

namespace ScheduleOne.Messaging;
public static class Resolvers
{
    private delegate string ResolverFunction(ResolverContext context, ResolvableArg arg);
    private const string Missing;
    private static readonly Dictionary<EResolverType, ResolverFunction> _resolverMap;
    public static string Resolve(ResolverContext context, ResolvableArg arg);
}