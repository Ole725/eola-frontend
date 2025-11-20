using _Colab.Scripts;
using _Colab.Scripts.UniNet;
using Mirror;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance;

    [SerializeField] private bool DebugLogs;
    [SerializeField] private bool displayGUI = true;
    GUIStyle debugStyle;


    Dictionary<string, Room> RoomDict = new Dictionary<string, Room>();

    /// <summary>
    /// The connection id this clients holds on the server, not the same as NetworkClient.connection.connectionId,
    /// gets set once the client gets a PlayerJoinRoomRequestResponseNetworkMessage
    /// </summary>
    int serverConnectionID = -1;
    string currentRoomName;
    private void Awake()
    {
        Instance = this;
        RoomDict = new Dictionary<string, Room>();
        ToggleRoomObjects(null);
        debugStyle = new GUIStyle();
        debugStyle.fontSize = 18;
        debugStyle.normal.textColor = Color.black;
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.RegisterRoom, HandleRegisterRoomEvent);

    }

    #region Testing
    private void OnGUI()
    {
        if (displayGUI)
        {
            GUILayout.BeginVertical(GUILayout.Height(Screen.height)); 
            GUILayout.FlexibleSpace();
            if (NetworkClient.isConnected)
            {
                GUILayout.Label("Client ServerconnectionID: " + serverConnectionID, debugStyle);
            }
            GUILayout.Label("RoomList: ", debugStyle);

            foreach (var entry in RoomDict.Values)
            {
                GUILayout.Label("Room: " + entry.RoomName, debugStyle);
                foreach (var player in entry.players)
                {
                    GUILayout.Label("Player: " + player, debugStyle);
                }
            }
            GUILayout.EndVertical();
        }
    }

    #endregion

    public Room CurrentRoom()
    {
        if (!string.IsNullOrEmpty(currentRoomName) && RoomDict.ContainsKey(currentRoomName))
        {
            return RoomDict[currentRoomName];
        }
        return null;
    }
    public Room GetPlayerRoom(int serverConnectionID)
    {
        return RoomDict.Values.Where(x => x.players.Contains(serverConnectionID)).FirstOrDefault();
    }
    public void SelectRoom(string roomName)
    {
        Debug.Log("[RM]:SelectRoom: " + roomName);
        var playerJoinRoomRequestNetworkMessage = new PlayerJoinRoomRequestNetworkMessage
        {
            roomName = roomName
        };
        NetworkClient.Send(playerJoinRoomRequestNetworkMessage);
    }
    public void RequestLeaveRoom()
    {
        var playerLeaveRoomRequestNetworkMessage = new PlayerLeaveRoomRequestNetworkMessage();
        NetworkClient.Send(playerLeaveRoomRequestNetworkMessage);
    }

    public List<Room> GetAvailableRooms()
    {
        return RoomDict.Values.ToList();
    }
    public bool SharesRoomWithLocalClient(int otherServerConnectionID)
    {
        return ShareRoom(serverConnectionID, otherServerConnectionID);
    }
    public bool ShareRoom(int serverConID1, int serverConID2)
    {
        foreach (var entry in RoomDict)
        {
            if (entry.Value.players.Contains(serverConID1) && entry.Value.players.Contains(serverConID2))
            {
                return true;
            }
        }
        return false;
    }
    public List<int> GetCurrentRoomRecipients(bool excludeLocalClient = false)
    {
        if(!string.IsNullOrEmpty(currentRoomName) && RoomDict.ContainsKey(currentRoomName))
        {
            if(excludeLocalClient)
            {
                return RoomDict[currentRoomName].players.Except(new List<int> { serverConnectionID}).ToList();
            }
            else
            {
                return RoomDict[currentRoomName].players;
            }
        }
        return new List<int>();
    }



    void HandleRegisterRoomEvent(object obj)
    {
        Room room = (Room)obj;
        if (!RoomDict.ContainsKey(room.RoomName))
        {
            RoomDict.Add(room.RoomName, room);
        }
        Debug.Log("Room Dict Count: " + RoomDict.Count);
    }

    private void OnEnable()
    {
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.NetworkEvent, HandleNetworkEvent);
    }
    private void OnDisable()
    {
        EventHub.Instance.UnsubscribeGlobalEvent(EGlobalEvent.NetworkEvent, HandleNetworkEvent);
    }
    private void HandleNetworkEvent(object args)
    {
        var netArgs = (NetworkEventArgs)args;

        if (DebugLogs)
            Debug.Log("[RM] Received Network event: " + netArgs.networkEventType);

        switch (netArgs.networkEventType)
        {
            case NetworkEventType.OnStartServer:
                NetworkServer.RegisterHandler<PlayerJoinRoomRequestNetworkMessage>(OnPlayerJoinRoomRequestReceivedOnServer);
                NetworkServer.RegisterHandler<PlayerLeaveRoomRequestNetworkMessage>(OnPlayerLeaveRoomRequestReceivedOnServer);
                break;
            case NetworkEventType.OnStopServer:
                NetworkServer.UnregisterHandler<PlayerJoinRoomRequestNetworkMessage>();
                NetworkServer.UnregisterHandler<PlayerLeaveRoomRequestNetworkMessage>();
                break;
            case NetworkEventType.OnStartClient:
                NetworkClient.RegisterHandler<PlayerJoinRoomRequestResponseNetworkMessage>(OnJoinRoomRequestResponse);
                NetworkClient.RegisterHandler<ServerRoomListUpdated>(OnServerRoomListUpdatedReceivedOnClient);
                break;
            case NetworkEventType.OnStopClient:
                NetworkClient.UnregisterHandler<PlayerJoinRoomRequestResponseNetworkMessage>();
                NetworkClient.UnregisterHandler<ServerRoomListUpdated>();
                break;
            case NetworkEventType.OnClientConnect:
                Debug.Log("[RM] OnClientConnect: " + netArgs.connectionID);
                foreach (var entry in RoomDict)
                {
                    entry.Value.players.Clear();
                }
                break;
            case NetworkEventType.OnClientDisconnect:
                Debug.Log("[RM] OnClientConnect: " + netArgs.connectionID);
                currentRoomName = "";
                serverConnectionID = -1;
                break;
            case NetworkEventType.OnServerConnect:
                // WHEN CLIENT JOINS, HE GETS THE CURRENT SERVERROOMLIST
                if (NetworkServer.connections.ContainsKey(netArgs.connectionID))
                {
                    NetworkServer.connections[netArgs.connectionID].Send(new ServerRoomListUpdated(RoomDict));
                }
                break;
            case NetworkEventType.OnServerDisconnect:
                ClientLeftRoom(netArgs.connectionID);
                break;
            case NetworkEventType.OnServerAddPlayer:

                break;
        }
    }
    #region Server
    void OnPlayerLeaveRoomRequestReceivedOnServer(NetworkConnectionToClient clientConnection, PlayerLeaveRoomRequestNetworkMessage msg)
    {
        Debug.Log("[RM]:OnPlayerLeaveRoomRequestReceivedOnServer from: " + clientConnection.connectionId);
        ClientLeftRoom(clientConnection.connectionId);
    }
    void OnPlayerJoinRoomRequestReceivedOnServer(NetworkConnectionToClient clientConnection, PlayerJoinRoomRequestNetworkMessage msg)
    {
        Debug.Log("[RM]:OnPlayerJoinRoomRequestReceivedOnServer from: " + clientConnection.connectionId + " room: " + msg.roomName);
        bool changed = false;
        foreach (var entry in RoomDict)
        {
            if (entry.Value.players.Contains(clientConnection.connectionId))
            {
                entry.Value.players.Remove(clientConnection.connectionId);
                changed = true;
            }
        }
        if (RoomDict.ContainsKey(msg.roomName))
        {
            if (!RoomDict[msg.roomName].players.Contains(clientConnection.connectionId) && RoomDict[msg.roomName].players.Count < Config.Instance.NetworkSettings.maxPlayers)
            {
                clientConnection.Send(new PlayerJoinRoomRequestResponseNetworkMessage(clientConnection.connectionId, msg.roomName));
                RoomDict[msg.roomName].players.Add(clientConnection.connectionId);
                changed = true;
            }
            else
            {
                clientConnection.Send(new PlayerJoinRoomRequestResponseNetworkMessage(clientConnection.connectionId, msg.roomName));
                Debug.LogWarning("Player: " + clientConnection.connectionId + " already present in room: " + msg.roomName);
            }
        }
        else
        {
            Debug.LogError("Rom with name: " + msg.roomName + " not found");
        }

        if (changed)
        {
            OnServerRoomListUpdated();
        }
    }
    void OnServerRoomListUpdated()
    {
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.ServerRoomListUpdated, RoomDict);
        Debug.Log("[RM]: Send RoomList Update " + RoomDict.Keys.Count + " rooms");
        NetworkServer.SendToAll(new ServerRoomListUpdated(RoomDict));
    }

    void ClientLeftRoom(int clientID)
    {
        Debug.Log("[RM]:ClientLeftRoom, clientID: " + clientID);
        bool changed = false;
        foreach (var entry in RoomDict)
        {
            if (entry.Value.players.Contains(clientID))
            {
                entry.Value.players.Remove(clientID);
                changed = true;
            }
        }

        if (changed)
        {
            OnServerRoomListUpdated();
        }
    }
    #endregion
    #region Client
    void OnJoinRoomRequestResponse(PlayerJoinRoomRequestResponseNetworkMessage args)
    {
        Debug.Log("[RM]:OnJoinRoomRequestResponse, serverConnectionID: " + args.serverConnectionID + " room: " + args.newRoom);
        serverConnectionID = args.serverConnectionID;
        currentRoomName = args.newRoom;
        if (NetworkClient.isConnected && NetworkClient.localPlayer != null && RoomDict.ContainsKey(currentRoomName))
        {
            ToggleRoomObjects(RoomDict[currentRoomName]);
            NetworkClient.localPlayer.gameObject.transform.position = RoomDict[currentRoomName].GetRandomSpawnPoint().position;
        }
    }

    void OnServerRoomListUpdatedReceivedOnClient(ServerRoomListUpdated args)
    {
        string dbg = "RoomList:";
        bool clientStillInRoom = false;
        for (int i = 0; i < args.roomNames.Count; i++)
        {
            if (RoomDict.ContainsKey(args.roomNames[i]))
            {
                if (args.roomMembers[i].Contains(serverConnectionID))
                {
                    clientStillInRoom = true;
                }

                RoomDict[args.roomNames[i]].players = args.roomMembers[i];
                dbg += args.roomNames[i] + ":" + string.Join(",", args.roomMembers[i]);
            }
            else
            {
                Debug.LogError("[RM]: Client doesn't have room: " + args.roomNames[i]);
            }
        }

        Debug.Log("[RM]: OnServerRoomListUpdatedReceivedOnClient: " + System.Environment.NewLine + dbg + " Client ID: " + serverConnectionID);

        if (!clientStillInRoom)
        {
            Debug.Log("[RM]: Client with severconID: " + serverConnectionID + " not in room anymore");
            currentRoomName = "";
            serverConnectionID = -1;
        }

        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.ServerRoomListUpdated, RoomDict);
        ToggleRoomObjects(CurrentRoom());

    }

    /// <summary>
    ///     Toggles the Room Objects for the selected Room
    /// </summary>
    /// <param name="selectedRoom"></param>
    public void ToggleRoomObjects(Room selectedRoom)
    {
        if (selectedRoom == null)
        {
            Debug.Log("No Room selected, Disabling all Room Objects!");
            foreach (var room in RoomDict.Values) room.EnableRoomObjects(false);
            return;
        }

        Debug.Log("[RM]:ToggleRoomObjects: " + selectedRoom.RoomName);

        foreach (var room in RoomDict.Values)
        {
            if (room == selectedRoom)
            {
                Debug.Log("Enabled Room Objects for: " + room.RoomName);
                room.EnableRoomObjects(true);
            }
            else
            {
                room.EnableRoomObjects(false);
            }
        }
    }
    #endregion
}




public struct PlayerJoinRoomRequestNetworkMessage : NetworkMessage
{
    public string roomName;
}
public struct PlayerJoinRoomRequestResponseNetworkMessage : NetworkMessage
{
    public int serverConnectionID;
    public string newRoom;

    public PlayerJoinRoomRequestResponseNetworkMessage(int serverConnectionID, string newRoom)
    {
        this.serverConnectionID = serverConnectionID;
        this.newRoom = newRoom;
    }
}
public struct PlayerLeaveRoomRequestNetworkMessage : NetworkMessage
{
}
public struct ServerRoomListUpdated : NetworkMessage
{
    public List<string> roomNames;
    public List<List<int>> roomMembers;

    public ServerRoomListUpdated(Dictionary<string, Room> roomDict)
    {
        this.roomNames = new List<string>();
        this.roomMembers = new List<List<int>>();
        foreach (var entry in roomDict)
        {
            roomNames.Add(entry.Key);
            roomMembers.Add(entry.Value.players);
        }
    }
}