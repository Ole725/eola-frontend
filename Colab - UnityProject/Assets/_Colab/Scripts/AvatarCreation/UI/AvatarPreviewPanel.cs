using Mirror;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
namespace Colab
{
    /// <summary>
    /// Avatar preview panel that is shown, before joining the game
    /// </summary>
    public class AvatarPreviewPanel : UIPanel
    {
        [Header("Scene References")]
        [SerializeField]
        private GameObject avatarPreviewLoadingIndicator;
        [SerializeField]
        private Button customAvatarSelectionBtn;
        [SerializeField]
        private Button presetAvatarSelectionBtn;

        [SerializeField]
        private GameObject avatarPreBanner;
        [SerializeField]
        private Button preBannerConfirmButton;
        [SerializeField]
        private Button preBannerCancelButton;

        [SerializeField] private TMP_Text nicknameText;


        private void Start()
        {
            customAvatarSelectionBtn.onClick.RemoveAllListeners();
            customAvatarSelectionBtn.onClick.AddListener(TogglePreBanner);

            presetAvatarSelectionBtn.onClick.RemoveAllListeners();
            presetAvatarSelectionBtn.onClick.AddListener(OnClickPresetAvatar);

            preBannerCancelButton.onClick.AddListener(TogglePreBanner);
            preBannerConfirmButton.onClick.AddListener(OnClickCustomAvatar);

            avatarPreBanner.SetActive(false);
        }

        private void TogglePreBanner()
        {
            if(avatarPreBanner.activeSelf)
            {
                avatarPreBanner.SetActive(false);
            }
            else
            {
                avatarPreBanner.SetActive(true);
            }
        }

        protected override void OnActivate(UIPanel previousPanel = null, object parameter = null)
        {
            base.OnActivate(previousPanel, parameter);
            avatarPreviewLoadingIndicator.SetActive(true);
            AvatarPreviewBox.Instance.LoadAvatarPreview(UserAvatarManager.Instance.UserAvatar, OnPreviewLoaded,CameraCaptureMode.FullBodyCamera);

        }
        protected override void OnDeactivate()
        {
            base.OnDeactivate();
        }

        void OnPreviewLoaded(string avatarUrl)
        {
            avatarPreviewLoadingIndicator.SetActive(false);
            nicknameText.text = MainManager.Instance.UserProfileSettings.username;
        }

        void OnClickCustomAvatar()
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarCreation, null, true));
            TogglePreBanner();
        }

        void OnClickPresetAvatar()
        {   
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.CloseUIPanel, new ClosePanelEventArgs(PanelID.AvatarPreview, false));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarSelection, null, false));
        }
    }

}