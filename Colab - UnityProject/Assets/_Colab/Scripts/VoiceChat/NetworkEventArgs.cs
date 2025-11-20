﻿using Mirror;

namespace _Colab.Scripts.UniNet
{
    /// <summary>
    ///     Contains data of a network event.
    /// </summary>
    public struct NetworkEventArgs : NetworkMessage
    {
        public NetworkEventType networkEventType;
        public short playerID;
        public int connectionID;

        public NetworkEventArgs(NetworkEventType networkEventType, NetworkConnectionToClient connection)
        {
            this.networkEventType = networkEventType;
            playerID = (short)(connection != null && connection.identity != null ? connection.identity.netId : 0);
            connectionID = connection != null ? connection.connectionId : 0;
        }
    }

    /// <summary>
    ///     This enum contains all network events that can be dispatched.
    /// </summary>
    public enum NetworkEventType
    {
        OnApplicationQuit,
        OnDestroy,
        OnServerConnect,
        OnServerDisconnect,
        OnServerReady,
        OnServerAddPlayer,
        OnServerError,
        OnServerChangeScene,
        OnServerSceneChanged,
        OnClientConnect,
        OnClientDisconnect,
        OnClientError,
        OnStartHost,
        OnStartServer,
        OnStartClient,
        OnStopServer,
        OnStopClient,
        OnStopHost
    }
}