using System;
using Mirror;
using UnityEngine;

namespace _Colab.Scripts.UI
{
    /// <summary>
    /// Manages the chat system within a networked game, allowing players to send and receive chat messages with URL detection and highlighting.
    /// </summary>
    public class ChatBehaviour : NetworkBehaviour
    {
        #region Unity Functions

        /// <summary>
        /// Enables the chat UI and subscribes to the message event when the player gains authority.
        /// </summary>
        // public override void OnStartAuthority()
        // {
        //     //Subscribe to Event send from TextChatManager once a messages has been entered
        //     EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.ChatMessageEntered, OnChatMessageEntered);
        // }
        private void OnEnable()
        {
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.ChatMessageEntered, OnChatMessageEntered);
        }

        private void OnDisable()
        {
            EventHub.Instance.UnsubscribeGlobalEvent(EGlobalEvent.ChatMessageEntered, OnChatMessageEntered);
        }
        #endregion

        #region Event Handlers
        private void OnChatMessageEntered(object obj)
        {
            Send(obj as string);
        }
        #endregion

        #region Networking Methods
        [Client]
        private void Send(string message)
        {
            Debug.Log("Sending message from client");
            var username = MainManager.Instance.UserProfileSettings.username;
            var room = RoomManager.Instance.CurrentRoom();
            CmdSendMessage(message, username, room.RoomName);
        }


        [Command]
        private void CmdSendMessage(string message, string username, string roomName)
        {
            //var localizedTime = GetLocalizedTime();
            //RpcHandleMessage($"[{localizedTime}] {username}: {message}");
            Debug.Log($"Sending {username}: {message} from room {roomName}");
            RpcHandleMessage($"{username}: {message}", roomName);
            //RpcHandleMessage($"[{localizedTime}] {connectionToClient.connectionId}: {message}");
        }



        [ClientRpc]
        private void RpcHandleMessage(string message, string room)
        {
            Debug.Log("Client Rpc Handle Message");
            var currentRoom = RoomManager.Instance.CurrentRoom();

            if (currentRoom.RoomName != room) return;

            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.ChatMessageReceived, message);
        }

        #endregion

        #region Helper Functions
        /// Retrieves the current time in the specified German time zone and formats it as HH:mm (hour:minute).
        private static string GetLocalizedTime()
        {
            try
            {
                TimeZoneInfo germanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
                DateTime germanTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, germanTimeZone);
                string localizedTime = germanTime.ToString("HH:mm");
                return localizedTime;
            }
            catch (Exception e)
            {
                Debug.LogError("TimeZone Exception: " + e.Message);
                Debug.Log("TimeZone Exception: Using UTC time instead.");
                return DateTime.UtcNow.ToString("HH:mm");
            }
        }
        #endregion
    }
}
