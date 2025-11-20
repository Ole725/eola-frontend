using System.Collections;
using _Colab.Scripts.UniNet;
using Colab;
using Mirror;
using UnityEngine;

/// <summary>
/// This class handels the main game logic and holds User Data.
/// </summary>
public class MainManager : MonoBehaviour
{
    public static MainManager Instance;

    /// <summary>
    /// This is the User Profile Settings of the current user.
    /// </summary>
    public UserProfileSettings UserProfileSettings = new UserProfileSettings();

    [SerializeField] private NetworkManager mirrorNetworkManager;
    public bool isFirstTimeUser = true;
    
    private void Awake()
    {
        Instance = this;
        isFirstTimeUser = UserProfileSettings.IsFirstTimeUser();
        UserProfileSettings.Load();
    }


    /// <summary>
    /// This method is used to connect the Client to the Game.
    /// </summary>
    public void JoinGame()
    {
        mirrorNetworkManager.StartClient();
    }
    /// <summary>
    ///     This method is used to disconnect the Client from the Game.
    /// </summary>
    public void LeaveRoom()
    {
        RoomManager.Instance.RequestLeaveRoom();
    }

    /// <summary>
    /// This method is used to disconnect the Client from the Game.
    /// </summary>
    public void DisconnectGame()
    {
        mirrorNetworkManager.StopClient();
    }

    /// <summary>
    /// This function is used to check if the user has the rights to use the prefab menu.
    /// </summary>
    /// <returns></returns>
    public bool HasPrefabRights()
    {
        return UserProfileSettings.role is "ROLE_ADMIN" or "ROLE_PROFESSOR" or "ROLE_USER";
    }

    /// <summary>
    /// This function is used to check if the user has the rights to use the announcement function.
    /// </summary>
    /// <returns></returns>
    public bool HasAnnouncementRights()
    {
        return UserProfileSettings.role is "ROLE_ADMIN" or "ROLE_PROFESSOR";
    }

    /// <summary>
    /// This function is used to check if the user has the rights to use the voice chat.
    /// </summary>
    /// <returns></returns>
    public bool HasVoiceChatRights()
    {
        return UserProfileSettings.role is "ROLE_ADMIN" or "ROLE_PROFESSOR" or "ROLE_USER";
    }

    /// <summary>
    /// This function is used to check if the user has the rights to use the emote menu.
    /// </summary>
    /// <returns></returns>
    public bool HasEmoteRights()
    {
        return UserProfileSettings.role is "ROLE_ADMIN" or "ROLE_PROFESSOR" or "ROLE_USER";
    }
}
