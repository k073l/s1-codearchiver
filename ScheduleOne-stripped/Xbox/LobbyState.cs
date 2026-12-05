using System;
using ScheduleOne.Networking;

namespace ScheduleOne.Xbox;
[Serializable]
public struct LobbyState
{
    public int Seq;
    public ELobbyState Phase;
    public string JoinCode;
    public string Version;
}