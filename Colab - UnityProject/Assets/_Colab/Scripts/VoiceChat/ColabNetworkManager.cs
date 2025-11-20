using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _Colab.Scripts.UI;
using Mirror;
using UnityEngine;

namespace _Colab.Scripts.UniNet
{
    /// <summary>
    ///     This class overrides the basic Mirror NetworkManager and is responsible for handling all network events.
    /// </summary>
    public class ColabNetworkManager : NetworkManager
    {
        //singleton with awake
        public static ColabNetworkManager Instance;
        [SerializeField] private AssetLibrary.AssetLibrary AssetLibrary;

        Dictionary<string, List<int>> RoomConnectionsDict = new Dictionary<string, List<int>>();
        Dictionary<int, GameObject> PlayerDict = new Dictionary<int, GameObject>();


        public override void Awake()
        {
            base.Awake();
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }


        private void OnEnable()
        {
            RegisterAssetLibraryPrefabs();
        }


        /// <summary>
        /// Only subscribed for on the Server. Whenever the ServerRoomList gets updated we iterate and compare changes to the current stored dictionary and act accordingly
        /// </summary>
        /// <param name="obj"></param>
        void OnServerRoomListUpdated(object obj)
        {
            Dictionary<string, List<int>> newRRoomConnectionsDict = new Dictionary<string, List<int>>();
            foreach (var entry in (Dictionary<string, Room>)obj)
            {
                newRRoomConnectionsDict.Add(entry.Key, new List<int>(entry.Value.players));
            }

            foreach (var client in NetworkServer.connections)
            {
                string previousRoom = RoomConnectionsDict.Keys.Where(x => RoomConnectionsDict[x].Contains(client.Value.connectionId)).FirstOrDefault();
                string currentRoom = newRRoomConnectionsDict.Keys.Where(x => newRRoomConnectionsDict[x].Contains(client.Value.connectionId)).FirstOrDefault();
                if (string.IsNullOrEmpty(previousRoom) && !string.IsNullOrEmpty(currentRoom))
                {
                    // PLAYER NEWLY JOINED A ROOM
                    Debug.Log("PLAYER NEWLY JOINED A ROOM: " + client.Value.connectionId);
                    SpawnPlayer(client.Value, ((Dictionary<string, Room>)obj)[currentRoom]);
                }
                else if (string.IsNullOrEmpty(currentRoom) && !string.IsNullOrEmpty(previousRoom))
                {
                    // PLAYER LEFT AND IS NOT PART OF ANY NEW ROOM
                    Debug.Log("PLAYER LEFT AND IS NOT PART OF ANY NEW ROOM: " + client.Value.connectionId);
                    DespawnPlayer(client.Value);
                }
                else if (currentRoom != previousRoom)
                {
                    // PLAYER CHANGED ROOM, POSITION CHANGE WILL BE HANDLED ON THE CLIENT IN ROOMMANAER, SINCE POSITION AUTHORITY IS SET TO SYNC FROM CLIENT TO SERVER
                }
            }
            string newRoomsString = "";
            foreach (var entry in newRRoomConnectionsDict)
            {
                newRoomsString += entry.Key + ": " + string.Join(",", entry.Value) + System.Environment.NewLine;
            }
            string prevRoomsString = "";
            foreach (var entry in RoomConnectionsDict)
            {
                prevRoomsString += entry.Key + ": " + string.Join(",", entry.Value) + System.Environment.NewLine;
            }

            Debug.Log("OnServerRoomListUpdated, new Rooms: " + System.Environment.NewLine + newRoomsString + "Prev Rooms: " + System.Environment.NewLine + prevRoomsString);
            RoomConnectionsDict = newRRoomConnectionsDict;

        }

        private void RegisterAssetLibraryPrefabs()
        {
            foreach (var asset in AssetLibrary.Assets) spawnPrefabs.Add(asset.gameObject);
        }

        public void SpawnPlayer(NetworkConnectionToClient conn, Room room)
        {
            Debug.Log("SpawnPlayer");
            // base.OnServerAddPlayer(conn);

            if (room == null)
            {
                Debug.LogError("Room not found");
                return;
            }

            var startPos = room.GetRandomSpawnPoint();
            Debug.Log("GetRandomSpawnPoint from Room: " + room.RoomName);
            var player = startPos != null
                ? Instantiate(playerPrefab, startPos.position, startPos.rotation)
                : Instantiate(playerPrefab);

            player.name = $"{playerPrefab.name} [connId={conn.connectionId}]";

            if (!PlayerDict.ContainsKey(conn.connectionId))
                PlayerDict.Add(conn.connectionId, player);

            //Finally spawn the player on the server
            NetworkServer.AddPlayerForConnection(conn, player);

            //Dispatch Networking Event
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnServerAddPlayer, conn);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }


        private void DespawnPlayer(NetworkConnectionToClient networkConnectionToClient)
        {
            var player = networkConnectionToClient.identity.gameObject.GetComponent<PlayerComponent>();
            player.DespawnAvatar();

            if (PlayerDict.ContainsKey(networkConnectionToClient.connectionId))
                PlayerDict.Remove(networkConnectionToClient.connectionId);

            NetworkServer.RemovePlayerForConnection(networkConnectionToClient, true);
        }

        #region Public Functions

        public override void OnApplicationQuit()
        {
            base.OnApplicationQuit();
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnApplicationQuit, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnDestroy, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }
        #region Client connect and disconnect
        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            Debug.Log("OnServerConnect, client ID: " + conn.connectionId);
            base.OnServerConnect(conn);
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnServerConnect, conn);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }
        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            Debug.Log("OnServerDisconnect , client ID: " + conn.connectionId);
            // has to be before base call because identity will be set to null
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnServerDisconnect, conn);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
            base.OnServerDisconnect(conn);
        }
        public override void OnServerError(NetworkConnectionToClient conn, TransportError error, string reason)
        {
            Debug.Log("OnServerError, client ID: " + conn.connectionId);
            base.OnServerError(conn, error, reason);
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnClientError, conn);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }

        public override void OnServerReady(NetworkConnectionToClient conn)
        {
            Debug.Log("OnServerReady, client ID: " + conn.connectionId);
            base.OnServerReady(conn);
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnServerReady, conn);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }
        public override void OnClientConnect()
        {
            Debug.Log("OnClientConnect");
            base.OnClientConnect();
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnClientConnect, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }

        public override void OnClientDisconnect()
        {
            Debug.Log("OnClientDisconnect");
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnClientDisconnect, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel,
                new OpenPanelEventArgs(PanelID.LoginPanel, null, true));

            base.OnClientDisconnect();
        }

        public override void OnClientError(TransportError error, string reason)
        {
            Debug.Log("OnClientError");
            base.OnClientError(error, reason);
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnClientError, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }
        #endregion
        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            Debug.Log("OnServerAddPlayer, client ID: " + conn.connectionId);

            // base.OnServerAddPlayer(conn);
            var startPos = RoomManager.Instance.GetPlayerRoom(conn.connectionId)?.GetRandomSpawnPoint();
            GameObject player = startPos != null
                ? Instantiate(playerPrefab, startPos.position, startPos.rotation)
                : Instantiate(playerPrefab);

            // instantiating a "Player" prefab gives it the name "Player(clone)"
            // => appending the connectionId is WAY more useful for debugging!
            player.name = $"{playerPrefab.name} [connId={conn.connectionId}]";
            NetworkServer.AddPlayerForConnection(conn, player);

            var networkArgs = new NetworkEventArgs(NetworkEventType.OnServerAddPlayer, conn);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }



        public override void OnServerChangeScene(string newSceneName)
        {
            Debug.Log("OnServerChangeScene");
            base.OnServerChangeScene(newSceneName);
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnServerChangeScene, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }

        public override void OnServerSceneChanged(string sceneName)
        {
            Debug.Log("OnServerSceneChanged");
            base.OnServerSceneChanged(sceneName);
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnServerSceneChanged, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }


        public override void OnStartHost()
        {
            Debug.Log("OnStartHost");
            base.OnStartHost();
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnStartHost, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }

        public override void OnStartServer()
        {
            Debug.Log("OnStartServer");
            base.OnStartServer();

            //TODO: Check if Host or Server to avoid overwriting server version number with local hosting
            if (gameObject.GetComponent<NetworkManager>().networkAddress != "localhost")
                StartCoroutine(VersionCheckController.Instance.UpdateServerVersionNumber());


            var networkArgs = new NetworkEventArgs(NetworkEventType.OnStartServer, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.ServerRoomListUpdated, OnServerRoomListUpdated);
        }



        public override void OnStartClient()
        {
            Debug.Log("OnStartClient");
            base.OnStartClient();
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnStartClient, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }

        public override void OnStopServer()
        {
            Debug.Log("OnStopServer");
            base.OnStopServer();
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnStopServer, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
            EventHub.Instance.UnsubscribeGlobalEvent(EGlobalEvent.ServerRoomListUpdated, OnServerRoomListUpdated);
        }

        public override void OnStopClient()
        {
            Debug.Log("OnStopClient");
            base.OnStopClient();
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnStopClient, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }

        public override void OnStopHost()
        {
            Debug.Log("OnStopHost");
            base.OnStopHost();
            var networkArgs = new NetworkEventArgs(NetworkEventType.OnStopHost, null);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }

        public override void OnClientNotReady()
        {
            base.OnClientNotReady();
            // var networkArgs = new NetworkEventArgs(NetworkEventType.OnClientNotReady, null);
            // EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.NetworkEvent, networkArgs);
        }

        #endregion
    }

}