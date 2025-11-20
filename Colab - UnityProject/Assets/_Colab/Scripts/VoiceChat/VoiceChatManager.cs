using System;
using System.Collections.Generic;
using System.Linq;
using _Colab.Scripts;
using _Colab.Scripts.UniNet;
using Adrenak.UniMic;
using Adrenak.UniVoice;
using Mirror;
using UnityEngine;

/// <summary>
///     Handles the voice chat communication. It implements IChatroomNetwork from the univoice git to send the voice chat
///     data using mirror
/// </summary>
public class VoiceChatManager : MonoBehaviour, IChatroomNetwork
{
    public static VoiceChatManager Instance;

    [SerializeField] public AnimationCurve playerAudioCurve;
    [SerializeField] public float maxPlayerAudioDistance = 15f;
    [SerializeField] private bool DebugLogs;
    [SerializeField] private bool displayGUI = true;


    GUIStyle debugStyle;
    /// <summary>
    ///     Whether the audio should be location dependent or not. Used for sending Announcements.
    /// </summary>
    public bool SpatialAudio = true;

    /// <summary>
    ///     The ChatroomAgent is the main class of the univoice git. It handles the audio input and output and the network
    ///     communication for each Client.
    /// </summary>
    public ChatroomAgent chatRoomAgent;

    Dictionary<short, int> PlayerIDServerConnectionIDLookUp = new Dictionary<short, int>();

    private void Awake()
    {
        Instance = this;
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.NetworkEvent, HandleNetworkEvent);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.MicDeviceChanged, OnMicDeviceChanged);
        debugStyle = new GUIStyle();
        debugStyle.fontSize = 18;
        debugStyle.normal.textColor = Color.black;
    }

    #region Testing

    private void OnGUI()
    {
        if (displayGUI)
        {
            GUILayout.BeginVertical();
            GUILayout.Label("Own Player ID: " + OwnID, debugStyle);

            GUILayout.Label("PlayerList:", debugStyle);
            foreach (var entry in PlayerIDServerConnectionIDLookUp)
            {
                GUILayout.Label("Player ID: " +entry.Key + "ConnectionID: " + entry.Value, debugStyle);
            }
            GUILayout.EndVertical();
        }
    }

    #endregion

    /// <summary>
    ///     Returns the net id of the local player
    /// </summary>
    public short OwnID
    {
        get
        {
            if (NetworkClient.localPlayer != null)
                return (short)NetworkClient.localPlayer.netId;
            return 0;
        }
    }

    /// <summary>
    ///     Returns a list of all connected player net ids
    /// </summary>
    public List<short> PeerIDs { get; private set; } = new();


    public event Action OnCreatedChatroom;
    public event Action<Exception> OnChatroomCreationFailed;
    public event Action OnClosedChatroom;
    public event Action<short> OnJoinedChatroom;
    public event Action<Exception> OnChatroomJoinFailed;
    public event Action OnLeftChatroom;
    public event Action<short> OnPeerJoinedChatroom;
    public event Action<short> OnPeerLeftChatroom;
    public event Action<short, ChatroomAudioSegment> OnAudioReceived;
    public event Action<short, ChatroomAudioSegment> OnAudioSent;


    #region Private Functions

    private void OnMicDeviceChanged(object obj)
    {
        Mic.Instance.SetDeviceIndex((int)obj);
        if (DebugLogs)
            Debug.Log("Mic Device Changed to: " + Mic.Instance.Devices[(int)obj]);
    }

    private void CreateNewChatroomAgent()
    {
        chatRoomAgent = new ChatroomAgent(this,
            new ColabUniVoiceUniMicInput(MainManager.Instance.UserProfileSettings.inputDeviceIndex,
                Config.Instance.VoiceChatSettings.Frequency,
                Config.Instance.VoiceChatSettings.SampleSize),
            new ColabUniVoiceAudioSourceOutput.Factory());
        chatRoomAgent.MuteSelf = true;
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.MicStateChanged, chatRoomAgent.MuteSelf);
    }

    private void HandleNetworkEvent(object args)
    {
        var netArgs = (NetworkEventArgs)args;

        if (DebugLogs)
            Debug.Log("Voice Chat Manager Received Network event: " + netArgs.networkEventType);

        switch (netArgs.networkEventType)
        {
            case NetworkEventType.OnStartServer:
                CreateNewChatroomAgent();
                OnCreatedChatroom?.Invoke();
                NetworkServer.RegisterHandler<AudioSegmentNetworkMessage>(OnAudioSegmentReceivedOnServer);
                break;
            case NetworkEventType.OnStopServer:
                OnClosedChatroom?.Invoke();
                NetworkServer.UnregisterHandler<AudioSegmentNetworkMessage>();
                break;
            case NetworkEventType.OnStartClient:
                break;
            case NetworkEventType.OnStopClient:
                break;
            case NetworkEventType.OnClientConnect:
                CreateNewChatroomAgent();
                OnJoinedChatroom?.Invoke(OwnID);
                NetworkClient.RegisterHandler<PeerListSyncArgs>(OnSyncPeerList);
                NetworkClient.RegisterHandler<AudioSegmentNetworkMessage>(OnAudioSegmentReceived);
                break;
            case NetworkEventType.OnClientDisconnect:
                DestroyChatroomAgent();
                NetworkClient.UnregisterHandler<PeerListSyncArgs>();
                NetworkClient.UnregisterHandler<AudioSegmentNetworkMessage>();
                OnLeftChatroom?.Invoke();
                break;
            case NetworkEventType.OnServerConnect:
                // WHEN CLIENT JOINS, HE GETS THE CURRENT PPER AND CONNECTIONIDS
                if (NetworkServer.connections.ContainsKey(netArgs.connectionID))
                {
                    NetworkServer.connections[netArgs.connectionID].Send(new PeerListSyncArgs(PlayerIDServerConnectionIDLookUp));
                }
                break;
            case NetworkEventType.OnServerDisconnect:
                PlayerIDServerConnectionIDLookUp.Remove(netArgs.playerID);
                PeerIDs = PlayerIDServerConnectionIDLookUp.Keys.ToList();

                NetworkServer.SendToAll(new PeerListSyncArgs(PlayerIDServerConnectionIDLookUp));
                break;
            case NetworkEventType.OnServerAddPlayer:
                PlayerIDServerConnectionIDLookUp.Add(netArgs.playerID, netArgs.connectionID);
                PeerIDs = PlayerIDServerConnectionIDLookUp.Keys.ToList();

                NetworkServer.SendToAll(new PeerListSyncArgs(PlayerIDServerConnectionIDLookUp));
                break;
        }
    }

    private void DestroyChatroomAgent()
    {
        Destroy(Mic.Instance.gameObject);
    }




    private void OnNetworkEvent(NetworkEventArgs args)
    {
        switch (args.networkEventType)
        {
            case NetworkEventType.OnServerAddPlayer:
                if (args.playerID != OwnID)
                {
                    OnPeerJoinedChatroom?.Invoke(args.playerID);
                    AssignAudioSourceToMixer(args.playerID);
                }

                break;
            case NetworkEventType.OnServerDisconnect:
                OnPeerLeftChatroom?.Invoke(args.playerID);
                break;
        }
    }

    private void OnSyncPeerList(PeerListSyncArgs args)
    {
        if (DebugLogs)
            Debug.Log("Client Received PeerListSyncArgs: ");


        PlayerIDServerConnectionIDLookUp = new Dictionary<short, int>();
        PeerIDs = args.PeerIDs;
        for (int i = 0; i < args.PeerIDs.Count; i++)
        {
            PlayerIDServerConnectionIDLookUp.Add(args.PeerIDs[i], args.ConnectionIDs[i]);
        }

        // MAKES SURE ALL PEERS ARE ADDED EVEN IF THE CLIENT JOINS AFTER OTHER CLIENTS
        if (chatRoomAgent != null)
            for (var i = 0; i < PeerIDs.Count; i++)
                if (!chatRoomAgent.PeerSettings.ContainsKey(PeerIDs[i]))
                    if (PeerIDs[i] != OwnID)
                    {
                        OnPeerJoinedChatroom?.Invoke(PeerIDs[i]);
                        AssignAudioSourceToMixer(PeerIDs[i]);
                    }
    }

    private void OnAudioSegmentReceivedOnServer(NetworkConnectionToClient clientConnection,
        AudioSegmentNetworkMessage args)
    {
        try
        {
            if (!RoomManager.Instance.ShareRoom(clientConnection.connectionId, PlayerIDServerConnectionIDLookUp[args.recipient]))
            {
                if (DebugLogs)
                    Debug.Log("VCM: Sender: " + clientConnection.connectionId + " not in the same room as Recipient: " + PlayerIDServerConnectionIDLookUp[args.recipient]);

                return;
            }


            NetworkServer.connections[PlayerIDServerConnectionIDLookUp[args.recipient]].Send(args,
                Config.Instance.VoiceChatSettings.PackageSendType == PackageSendType.Unreliable
                    ? Channels.Unreliable
                    : Channels.Reliable);
        }
        catch (Exception e)
        {
            Debug.LogError("Error sending audio segment to client: " + e.Message);
        }
    }

    private void OnAudioSegmentReceived(AudioSegmentNetworkMessage args)
    {
        var audioSegmentMsg = new ChatroomAudioSegment
        {
            segmentIndex = args.segmentIndex,
            frequency = args.frequency,
            channelCount = args.channelCount,
            samples = args.samples
        };
        GetAudioSourceObjectForID(args.sender).spatialBlend = args.SpatialAudio ? 1 : 0;

        OnAudioReceived?.Invoke(args.sender, audioSegmentMsg);
    }

    private void AssignAudioSourceToMixer(short peerID)
    {
        GetAudioSourceObjectForID(peerID).outputAudioMixerGroup = Config.Instance.VoiceChatSettings.AudioMixerGroup;
    }

    #endregion

    #region Public Methods

    /// <summary>
    ///     Necessary for the IChatroomNetwork Interface but not used
    /// </summary>
    /// <param name="data"></param>
    /// <exception cref="NotImplementedException"></exception>
    public void CloseChatroom(object data = null)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    ///     Necessary for the IChatroomNetwork Interface but not used
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public void Dispose()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    ///     Necessary for the IChatroomNetwork Interface but not used
    /// </summary>
    /// <param name="data"></param>
    /// <exception cref="NotImplementedException"></exception>
    public void HostChatroom(object data = null)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    ///     Necessary for the IChatroomNetwork Interface but not used
    /// </summary>
    /// <param name="data"></param>
    /// <exception cref="NotImplementedException"></exception>
    public void JoinChatroom(object data = null)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    ///     Necessary for the IChatroomNetwork Interface but not used
    /// </summary>
    /// <param name="data"></param>
    /// <exception cref="NotImplementedException"></exception>
    public void LeaveChatroom(object data = null)
    {
        throw new NotImplementedException();
    }


    /// <summary>
    ///     Sends Audio data via the network from Client.
    /// </summary>
    public void SendAudioSegment(short recipient, ChatroomAudioSegment data)
    {
        if (NetworkClient.localPlayer)
        {
            if (!RoomManager.Instance.SharesRoomWithLocalClient(PlayerIDServerConnectionIDLookUp[recipient]))
            {
                return;
            }
            NetworkClient.Send(new AudioSegmentNetworkMessage(OwnID, recipient, data, SpatialAudio), Config.Instance.VoiceChatSettings.PackageSendType==PackageSendType.Reliable? Channels.Reliable : Channels.Unreliable);
            OnAudioSent?.Invoke(recipient, data);
        }
        // NetworkClient.Send(new AudioSegmentNetworkMessage(OwnID, recipient, data, SpatialAudio));
        // OnAudioSent?.Invoke(recipient, data);
    }

    /// <summary>
    ///     Returns the GameObject on which the Mic is located, the is only one on each client, not one for every connected
    ///     client, since its the microphone.
    /// </summary>
    public GameObject GetChatRoomAgentMicObject()
    {
        return Mic.Instance.gameObject;
    }

    /// <summary>
    ///     Returns the GameObject on which the AudioSource for a specific player id is located
    /// </summary>
    /// <param name="peerID">the player objects net id</param>
    public GameObject GetAudioOutputObjectForID(short peerID)
    {
        if (chatRoomAgent != null && chatRoomAgent.PeerOutputs.ContainsKey(peerID))
            return ((ColabUniVoiceAudioSourceOutput)chatRoomAgent.PeerOutputs[peerID]).gameObject;

        return null;
    }

    /// <summary>
    ///     Returns the AudioSource object for a specific player id
    /// </summary>
    /// <param name="peerID">the player objects net id</param>
    public AudioSource GetAudioSourceObjectForID(short peerID)
    {
        if (chatRoomAgent != null && chatRoomAgent.PeerOutputs.ContainsKey(peerID))
            return ((ColabUniVoiceAudioSourceOutput)chatRoomAgent.PeerOutputs[peerID]).AudioSource;

        return null;
    }

    /// <summary>
    ///     Returns the mute status for a specific player id
    /// </summary>
    /// <param name="peerID">the player objects net id</param>
    public bool GetMuteStatusForID(short peerID)
    {
        return chatRoomAgent.PeerSettings[peerID].muteThem;
    }

    /// <summary>
    ///     Sets the mute status object for a specific player id
    /// </summary>
    /// <param name="peerID">the player objects net id</param>
    /// <param name="state">whether the player should be muted or not</param>
    public void SetMuteStatusForID(short peerID, bool state)
    {
        chatRoomAgent.PeerSettings[peerID].muteThem = state;
    }



    /// <summary>
    ///     Sets the mute status for a specific player id
    /// </summary>
    /// <param name="peerID"></param>
    /// <param name="state"></param>
    public void SetOwnMuteStatusForID(short peerID, bool state)
    {
        if (chatRoomAgent.PeerSettings.ContainsKey(peerID)) chatRoomAgent.PeerSettings[peerID].muteSelf = state;
    }

    /// <summary>
    ///     Sets the mute status for the local Mic
    /// </summary>
    /// <param name="state">whether the local player is muted or not</param>
    public void ToggleOwnMuteState()
    {
        chatRoomAgent.MuteSelf = !chatRoomAgent.MuteSelf;
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.MicStateChanged, chatRoomAgent.MuteSelf);
    }

    /// <summary>
    ///     Gets the mute status for the local Mic
    /// </summary>
    public bool GetOwnMuteStatus()
    {
        return chatRoomAgent.MuteSelf;
    }

    /// <summary>
    ///     Returns the volume level for a specific player id
    /// </summary>
    /// <param name="peerID">the player objects net id</param>
    public float GetVolumeLevelForID(short peerID)
    {
        return GetAudioSourceObjectForID(peerID).volume;
    }

    /// <summary>
    ///     Sets the volume level object for a specific player id
    /// </summary>
    /// <param name="peerID">the player objects net id</param>
    /// <param name="volume">normalized volume level</param>
    public void SetVolumeLevelForID(short peerID, float volume)
    {
        GetAudioSourceObjectForID(peerID).volume = Mathf.Clamp01(volume);
    }


    /// <summary>
    ///     Sets SpatialAudio State to make sent audio location dependent or independent
    /// </summary>
    /// <param name="state">whether the audio should be location dependent or not</param>
    public void ToggleAnnouncementState()
    {
        SpatialAudio = !SpatialAudio;
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.AnnouncementStateChanged, SpatialAudio);
        if (chatRoomAgent.MuteSelf) ToggleOwnMuteState();
    }

    #endregion
}