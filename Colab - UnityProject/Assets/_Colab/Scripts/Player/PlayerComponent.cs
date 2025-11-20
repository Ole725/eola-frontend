using System;
using Colab;
using Mirror;
using TMPro;
using UnityEngine;

/// <summary>
/// Class handling the Player GameObject.
/// </summary>
public class PlayerComponent : NetworkBehaviour
{
    /// <summary>
    /// Avatar URL of the Player synchronized over Network.
    /// </summary>
    [SyncVar(hook = nameof(OnAvatarUrlChanged))]
    public string avatarUrl;

    /// <summary>
    /// Username of the Player synchronized over Network.
    /// </summary>
    [SyncVar]
    public string username;

    [SerializeField]
    public TMP_Text usernameText;
    private GameObject avatar;
    private ColabNetworkAnimator PlayerAnimator;
    [SyncVar]
    public bool IsTalking = false;
    [SyncVar]
    public string playerRole;
    private void Start()
    {
        if (isLocalPlayer)
        {
            ChangeAvatar(MainManager.Instance.UserProfileSettings.avatarUrl);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.SelectedAvatarChanged, HandleSelectedAvatarChangedEvent);
            username = MainManager.Instance.UserProfileSettings.username;
            playerRole = MainManager.Instance.UserProfileSettings.role;
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.MicStateChanged, OnTalkingStateChange);
        }

        GameObject audioSourceObject = VoiceChatManager.Instance.GetAudioOutputObjectForID((short)GetComponent<NetworkIdentity>().netId);

        if (audioSourceObject != null)
        {
            audioSourceObject.transform.SetParent(transform);
            audioSourceObject.transform.localPosition = Vector3.zero;
        }

        EventHub.Instance.DispatchObjectSpecificEvent(ELocalEvent.PlayerObjectSetupCompleted, this, this.gameObject.GetInstanceID());

        if (GetComponent<NetworkIdentity>().isLocalPlayer)
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, this);
        }

        PlayerAnimator = GetComponent<ColabNetworkAnimator>();
        IsTalking = false;
        
    }


    #region Public Functions
    /// <summary>
    /// Plays an animation on the Player.
    /// </summary>
    /// <param name="animation"></param>
    /// <param name="playbackSpeed"></param>
    /// <param name="onLayer"></param>
    /// <param name="onAnimationFinished"></param>
    public void PlayAnimation(EAnimationID animation, float playbackSpeed = 1, EAnimationLayers onLayer = EAnimationLayers.FullBody, Action onAnimationFinished = null)
    {
        if (PlayerAnimator != null)
        {
            PlayerAnimator.PlayAnimation(animation, playbackSpeed, onLayer, onAnimationFinished);
        }
    }

    /// <summary>
    /// Changes the Avatar of the Player.
    /// </summary>
    /// <param name="newAvatarURL"></param>
    public void ChangeAvatar(string newAvatarURL)
    {
        if (isLocalPlayer && newAvatarURL != avatarUrl)
        {
            if (!string.IsNullOrEmpty(avatarUrl) && avatar != null)
            {
                UserAvatarManager.Instance.PoolAvatar(avatarUrl, avatar);
            }
            avatarUrl = newAvatarURL;
            if (UserAvatarManager.Instance.TryGetAvatarInstance(newAvatarURL, out avatar, OnAvatarLoaded))
            {
                SetupUserAvatar(avatar);
            }
        }
    }

    #endregion

    #region Private Functions
    void HandleSelectedAvatarChangedEvent(object avatarURL)
    {
        ChangeAvatar((string)avatarURL);
    }
    private void OnTalkingStateChange(object obj)
    {
        IsTalking = !(bool)obj;
        Debug.Log("is talking changed "+ IsTalking);
    }

    void OnAvatarUrlChanged(string oldAvatarUrl, string newAvatarUrl)
    {
        if (!isLocalPlayer)
        {
            if (!string.IsNullOrEmpty(oldAvatarUrl) && avatar != null)
            {
                UserAvatarManager.Instance.PoolAvatar(oldAvatarUrl, avatar);
            }

            if (UserAvatarManager.Instance.TryGetAvatarInstance(newAvatarUrl, out avatar, OnAvatarLoaded))
            {
                SetupUserAvatar(avatar);
            }
        }
    }

    void OnDestroy()
    {
        if (GetComponent<NetworkIdentity>().isLocalPlayer)
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, this);
        }

        EventHub.Instance.UnsubscribeGlobalEvent(EGlobalEvent.SelectedAvatarChanged, HandleSelectedAvatarChangedEvent);
    }

    void OnAvatarLoaded(string url, GameObject avatar)
    {
        this.avatar = avatar;
        SetupUserAvatar(avatar);
    }

    void SetupUserAvatar(GameObject userAvatar)
    {
        //Sets Avatar as Child
        userAvatar.transform.SetParent(this.transform);
        userAvatar.transform.localPosition = Vector3.zero;
        userAvatar.transform.localRotation = Quaternion.identity;
        GetComponent<ColabNetworkAnimator>().SetupAnimator(userAvatar.GetComponent<Animator>());

        //Sets Render Queue of Avatar Material to 3999 to be rendered over outline
        userAvatar.GetComponentInChildren<SkinnedMeshRenderer>().material.renderQueue = 3999;
    }

    public void DespawnAvatar()
    {
        if (avatar != null) UserAvatarManager.Instance.PoolAvatar(avatarUrl, avatar);
    }
    #endregion
}
