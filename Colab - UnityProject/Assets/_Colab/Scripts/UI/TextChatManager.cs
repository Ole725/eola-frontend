using System.Text.RegularExpressions;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Colab.Scripts.UI
{
    /// <summary>
    /// Manages the chat system within a networked game, allowing players to send and receive chat messages with URL detection and highlighting.
    /// </summary>
    public class TextChatManager : UIWindow, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private GameObject chatContainer = null;
        [SerializeField] private CanvasGroup chatFieldCanvasGroup;
        [SerializeField] private TMP_Text chatText = null;
        [SerializeField] private TMP_InputField inputField = null;
        [SerializeField] private Button sendButton;



        private bool chatMarkFieldActive = false;
        private bool localPlayerSpawned = false;
        [SerializeField] public bool chatActive = false;
        [SerializeField] private float timeToFade = 10.0f;
        private float timer;
        public bool cursorOverWindow = false;

        #region Unity Methods
        private void Awake()
        {
            base.Awake();
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerObjectDestroyed);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.CloseUIWindow, OnCloseUIWindow);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.GameStateChanged, OnGameStateChanged);
        }

        private void OnGameStateChanged(object obj)
        {
            var objState = (GameState)obj;
            if (objState == GameState.Chatting) return;
            if (objState == GameState.Normal) return;
            timer = 0.1f;
        }

        private void OnCloseUIWindow(object obj)
        {
            timer = 0.1f;
        }

        private void Update()
        {
            if (localPlayerSpawned)
            {
                if (chatActive)
                {
                    SimplePlayerMovement.Instance.BlockMovement(true);
                    HotkeyController.Instance.BlockHotkeys(true);

                    if (Input.GetKeyDown(KeyCode.Return))
                    {
                        if (inputField.text != string.Empty)
                        {
                            SendMessage();
                        }
                        else
                        {
                            DeactivateChatInput();
                        }
                    }
                    else if (Input.GetKeyDown(KeyCode.Escape) )
                    {
                        DeactivateChatInput();
                    } else if (!cursorOverWindow)
                    {
                        if (Input.GetKeyDown(KeyCode.Mouse0))
                        {
                            DeactivateChatInput();
                        }
                    }
                    else if (inputField.text != string.Empty)
                    {
                        sendButton.interactable = true;
                    }
                    else
                    {
                        sendButton.interactable = false;
                    }
                }
                else
                {
                    if (Input.GetKeyDown(KeyCode.Return) && UIPanelManager.Instance.openPanels.Count == 0)
                    {
                        ActivateChatInput();
                    }
                }

                StartFadeChat();
            }
        }

        

        private bool IsMouseOverRect(RectTransform rectTransform)
        {
            Vector2 mousePosition = Input.mousePosition;
            return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, mousePosition);
        }

        #endregion

        #region Event Handlers
        private void OnChatMessageReceived(object obj)
        {
            var message = DetectAndHighlightUrls(obj as string);
            chatText.text += $"\n{message}";
            ResetChatFade();
        }

        private void OnLocalPlayerObjectSpawned(object obj)
        {
            localPlayerSpawned = true;
            Activate();
            ResetChatFade();
            inputField.interactable = false;
            sendButton.interactable = false;
            chatText.text = string.Empty;
            chatContainer.SetActive(true);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.ChatMessageReceived, OnChatMessageReceived);
        }

        private void OnLocalPlayerObjectDestroyed(object obj)
        {
            //Deactivate();
            localPlayerSpawned = false;
            EventHub.Instance.UnsubscribeGlobalEvent(EGlobalEvent.ChatMessageReceived, OnChatMessageReceived);
        }
        #endregion

        #region Chat Interface Methods
        private void StartFadeChat()
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
                if (timer <= 0)
                {
                    chatFieldCanvasGroup.DOFade(0, 0.4f);
                }
            }
        }

        private void ResetChatFade()
        {
            timer = timeToFade;
            chatFieldCanvasGroup.alpha = 1;
        }
        #endregion

        #region Chat Message Methods
        private void DeactivateChatInput()
        {
            sendButton.interactable = false;
            inputField.interactable = false;
            inputField.text = string.Empty;
            chatActive = false;
            ResetChatFade();
            StartFadeChat();
            SimplePlayerMovement.Instance.BlockMovement(false);
            HotkeyController.Instance.BlockHotkeys(false);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.GameStateChanged, GameState.Normal);
        }

        public void ActivateChatInput()
        {
            SimplePlayerMovement.Instance.BlockMovement(true);
            HotkeyController.Instance.BlockHotkeys(true);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.GameStateChanged, GameState.Chatting);
            inputField.interactable = true;
            inputField.Select();
            chatActive = true;
            ResetChatFade();
            StartFadeChat();
        }

        /// <summary>
        /// Sends a chat message to the server.
        /// </summary>
        public void SendMessage()
        {
            if (inputField.text != string.Empty)
            {
                var message = inputField.text;
                EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.ChatMessageEntered, message);
                DeactivateChatInput();
            }
        }

        /// <summary>
        /// Detects and highlights URLs in a text message, making them clickable.
        /// </summary>
        /// <param name="text">The text message to process.</param>
        /// <returns>The processed text with clickable URLs.</returns>
        private string DetectAndHighlightUrls(string text)
        {
            // Adjusted pattern to detect URLs starting with http, https, or www
            var pattern = @"(https?://\S+|www\.\S+)";
            var regex = new Regex(pattern);
            var matches = regex.Matches(text);

            foreach (Match match in matches)
            {
                var url = match.Value;
                var clickableURL = $"<color=blue><link=\"{url}\"><u>{url}</u></link></color>";
                text = text.Replace(url, clickableURL);
            }

            return text;
        }
        #endregion

        public void OnPointerEnter(PointerEventData eventData)
        {
            cursorOverWindow = true;
            if (chatFieldCanvasGroup.alpha == 1)
            {
                SimplePlayerMovement.Instance.BlockCameraZoom(true);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            cursorOverWindow = false;
            SimplePlayerMovement.Instance.BlockCameraZoom(false);
        }

        // public void OnPointerClick(PointerEventData eventData)
        // {
        //     if (chatActive && !cursorOverWindow)
        //     {
        //         DeactivateChatInput();
        //     }
        // }
    }
}