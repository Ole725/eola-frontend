using _Colab.Scripts.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Colab
{
    /// <summary>
    /// Controls the behavior of an emote wheel that is shown/hidden when a specific mouse button is pressed.
    /// </summary>
    public class EmoteWheelController : UIWindow
    {
        public static EmoteWheelController Instance;
        [SerializeField] private KeyCode emoteWheelKeycode;
        [SerializeField] private Button closeButton;
        private bool localPlayerSpawned = false;


        private void Awake()
        {
            base.Awake();
            Instance = this;
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.CloseUIWindow, OnCloseUIWindow);
            closeButton.onClick.AddListener(ToggleEmoteWheel);
        }

        private void OnDestroy()
        {
            EventHub.Instance.UnsubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerObjectDestroyed);
        }
        private void OnCloseUIWindow(object obj)
        {
            CloseEmoteWheel();
        }
        private void OnLocalPlayerObjectSpawned(object obj)
        {
            localPlayerSpawned = true;
        }
        private void OnLocalPlayerObjectDestroyed(object obj)
        {
            localPlayerSpawned = false;
        }
        public void ToggleEmoteWheel()
        {
            if (Active)
            {
                CloseEmoteWheel();
            }
            else
            {
                OpenEmoteWheel();
            }
        }
        private void CloseEmoteWheel()
        {
            Deactivate();
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.GameStateChanged, GameState.Normal);
        }
        private void OpenEmoteWheel()
        {
            Activate();
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.GameStateChanged, GameState.EmoteWheel);
        }
    }
}