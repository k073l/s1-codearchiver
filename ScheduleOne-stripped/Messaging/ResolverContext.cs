using ScheduleOne.NPCs;

namespace ScheduleOne.Messaging;
public struct ResolverContext
{
    public NPC NPC;
    public ResolverContext(NPC npc);
}