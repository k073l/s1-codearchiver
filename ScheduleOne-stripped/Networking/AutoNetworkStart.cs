using FishNet.Managing;
using FishNet.Transporting;
using UnityEngine;

namespace ScheduleOne.Networking;
[RequireComponent(typeof(NetworkManager))]
public class AutoNetworkStart : MonoBehaviour
{
    private enum EAutoStartType
    {
        Disabled,
        Host,
        Server,
        Client
    }

    [SerializeField]
    private EAutoStartType _autoStartType;
    [SerializeField]
    private Transport _transport;
}