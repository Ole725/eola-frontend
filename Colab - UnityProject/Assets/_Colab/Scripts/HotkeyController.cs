using _Colab.Scripts.AssetLibrary;
using _Colab.Scripts.UI;
using Colab;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _Colab.Scripts
{
    /// <summary>
    /// This class is used to manage Hotkeys.
    /// </summary>
    public class HotkeyController : MonoBehaviour
    {
        public static HotkeyController Instance;
        PlayerComponent localPlayerComponent;

        [SerializeField] private EAnimationID animationd1; // Index specifying the dance animation to play.
        [SerializeField] private EAnimationID animationd2; // Index specifying the dance animation to play.
        [SerializeField] private EAnimationID animationd3; // Index specifying the dance animation to play.
        [SerializeField] private EAnimationID animationd4; // Index specifying the dance animation to play.
        [SerializeField] private EAnimationID animationd5; // Index specifying the dance animation to play.
        [SerializeField] private EAnimationID animationd6; // Index specifying the dance animation to play.

        public bool blockHotkeys = false;
        private bool localPlayerSpawned = false;
        public bool pushToTalkEnabled = false;

        private void Awake()
        {
            Instance = this;
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerObjectDestroyed);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.PushToTalkStateChanged, OnPushToTalkStateChanged);
        }
        private void OnPushToTalkStateChanged(object obj)
        {
            pushToTalkEnabled = (bool)obj;
        }
        private void Update()
        {
            if (!localPlayerSpawned) return;
            if (blockHotkeys) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (GameStateManager.Instance.CurrentState == GameState.Normal)
                {
                    if (UIGameplayHUD.Instance.Active)
                    {
                        UIGameplayHUD.Instance.Deactivate();

                        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.MainMenu, null, false));
                        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarPreview, null, false));
                    }
                    else if (!UIGameplayHUD.Instance.Active)
                    {
                        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.None, null, true));
                        UIGameplayHUD.Instance.Activate();
                    }
                }
                else
                {
                    EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.CloseUIWindow, GameState.Normal);
                }
            }

            if (Input.anyKeyDown)
            {
                switch (Input.inputString)
                {
                    case "e":
                        ScreenshotController.Instance.ToggleScreenshotUI();
                        break;
                    case "b":
                        if (!MainManager.Instance.HasPrefabRights()) return;
                        AssetLibraryUIManager.Instance.ToggleAssetLibraryUI();
                        break;
                    case "i":
                        TutorialUIWindow.Instance.ToggleTutorialWindow();
                        break;
                    case "m":
                        if (!MainManager.Instance.HasVoiceChatRights()) return;
                        // EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.MicStateChanged, !VoiceChatManager.Instance.chatRoomAgent.MuteSelf);
                        if (!pushToTalkEnabled)
                            VoiceChatManager.Instance.ToggleOwnMuteState();
                        break;
                    case "k":
                        if (!MainManager.Instance.HasAnnouncementRights()) return;
                        // EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.AnnouncementStateChanged, !VoiceChatManager.Instance.SpatialAudio);
                        VoiceChatManager.Instance.ToggleAnnouncementState();
                        break;
                    case "c":
                        if (!MainManager.Instance.HasEmoteRights()) return;
                        EmoteWheelController.Instance.ToggleEmoteWheel();
                        break;
                    case "1":
                        if(localPlayerComponent!=null)
                        {
                            localPlayerComponent.PlayAnimation(animationd1);
                        }
                        break;
                    case "2":
                        if(localPlayerComponent!=null)
                        {
                            localPlayerComponent.PlayAnimation(animationd2);
                        }
                        break;
                    case "3":
                        if(localPlayerComponent!=null)
                        {
                            localPlayerComponent.PlayAnimation(animationd3);
                        }
                        break;
                    case "4":
                        if(localPlayerComponent!=null)
                        {
                            localPlayerComponent.PlayAnimation(animationd4);
                        }
                        break;
                    case "5":
                        if(localPlayerComponent!=null)
                        {
                            localPlayerComponent.PlayAnimation(animationd5);
                        }
                        break;
                    case "6":
                        if(localPlayerComponent!=null)
                        {
                            localPlayerComponent.PlayAnimation(animationd6);
                        }
                        break;
                }
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (!MainManager.Instance.HasVoiceChatRights()) return;

                bool muted = VoiceChatManager.Instance.GetOwnMuteStatus();
                if (pushToTalkEnabled && muted)
                {
                    VoiceChatManager.Instance.ToggleOwnMuteState();
                }
            }
            if (Input.GetKeyUp(KeyCode.Space))
            {
                if (!MainManager.Instance.HasVoiceChatRights()) return;

                if (pushToTalkEnabled)
                {
                    VoiceChatManager.Instance.ToggleOwnMuteState();
                }
            }
        }

        /// <summary>
        /// Blocks all hotkeys.
        /// </summary>
        /// <param name="state"></param>
        public void BlockHotkeys(bool state)
        {
            blockHotkeys = state;
        }


        private void OnLocalPlayerObjectSpawned(object obj)
        {
            localPlayerSpawned = true;
            localPlayerComponent = (PlayerComponent)obj;
            blockHotkeys = false;
        }

        private void OnLocalPlayerObjectDestroyed(object obj)
        {
            localPlayerSpawned = false;
            blockHotkeys = true;
        }
    }
}