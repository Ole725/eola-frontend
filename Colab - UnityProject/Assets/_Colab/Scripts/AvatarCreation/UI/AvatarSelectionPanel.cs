
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
namespace Colab
{
    /// <summary>
    /// Panel in which the user can select a preset avatar or start a custom avatar creation process
    /// </summary>
    public class AvatarSelectionPanel : UIPanel
    {

        [Header("Scene References")]
        [SerializeField]
        private AvatarPresetSelectionUIWindow MaleAvatarPresetSelectionWindow;
        [SerializeField]
        private AvatarPresetSelectionUIWindow FemaleAvatarPresetSelectionWindow;
        

        [SerializeField]
        private Button CancelAvatarButton;
        [SerializeField]
        private Button ConfirmAvatarButton;
        [SerializeField]
        private GameObject avatarPreviewLoadingIndicator;
        [SerializeField]
        private TextMeshProUGUI confirmAvatarButtonText;


        [Header("Settings")]
        [SerializeField]
        private Color ConfirmAvatarButtonSelectedColor;
        [SerializeField]
        private Color ConfirmAvatarButtonUnselectedColor;
        [SerializeField]
        private string ConfirmAvatarButtonSelectedText;
        [SerializeField]
        private string ConfirmAvatarButtonUnselectedText;



        private bool isCustomAvatarSelected = false;

        //internal helper variables
        string previewAvatarUrl;
        string PreviewAvatarUrl
        {
            get
            {
                return previewAvatarUrl;
            }
            set
            {
                if (previewAvatarUrl != value)
                {
                    previewAvatarUrl = value;
                    avatarPreviewLoadingIndicator.SetActive(true);
                    AvatarPreviewBox.Instance.LoadAvatarPreview(previewAvatarUrl, OnPreviewAvatarLoaded, CameraCaptureMode.FullBodyCamera);

                }
            }
        }


        OutfitGenderFilter filter;
        OutfitGenderFilter Filter
        {
            get
            {
                return filter;
            }
            set
            {
                if (filter != value)
                {
                    filter = value;
                    OnPresetFilterChanged(filter);
                }
            }
        }
        


        private void Start()
        {
            CancelAvatarButton.onClick.RemoveAllListeners();
            CancelAvatarButton.onClick.AddListener(CloseThisPanel);

            ConfirmAvatarButton.onClick.RemoveAllListeners();
            ConfirmAvatarButton.onClick.AddListener(OnClickConfirm);

            MaleAvatarPresetSelectionWindow.SelectionChanged += OnAvatarPresetSelectionChanged;
            FemaleAvatarPresetSelectionWindow.SelectionChanged += OnAvatarPresetSelectionChanged;
        }

        private void CloseThisPanel()
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.CloseUIPanel, new ClosePanelEventArgs(PanelID.AvatarSelection, false));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarPreview, null, false));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.MainMenu, null, false));
        }


        protected override void OnActivate(UIPanel previousPanel = null, object parameter = null)
        {
            base.OnActivate(previousPanel, parameter);
            PreviewAvatarUrl = UserAvatarManager.Instance.UserAvatar;
            if (Filter == OutfitGenderFilter.None)
            {
                Filter = OutfitGenderFilter.Female;
            }

            if (string.IsNullOrEmpty(PreviewAvatarUrl))
            {
                Debug.Log("User Avatar is empty");
            }
            else
            {
                Debug.Log("User Avatar is: " + PreviewAvatarUrl);
            }
        }
        public override void Deactivate(float overrideFadeTime = 0)
        {
            base.Deactivate(overrideFadeTime);

        }
        void OnPresetFilterChanged(OutfitGenderFilter presetFilter)
        {
            switch (presetFilter)
            {
                case OutfitGenderFilter.None:
                    MaleAvatarPresetSelectionWindow.Deactivate();
                    FemaleAvatarPresetSelectionWindow.Deactivate();
                    break;
                case OutfitGenderFilter.Male:
                    MaleAvatarPresetSelectionWindow.Activate(null, PreviewAvatarUrl);
                    FemaleAvatarPresetSelectionWindow.Deactivate();
                    OnAvatarPresetSelectionChanged(MaleAvatarPresetSelectionWindow.GetCurrentSelectedPreset());
                    break;
                case OutfitGenderFilter.Female:
                    MaleAvatarPresetSelectionWindow.Deactivate();
                    FemaleAvatarPresetSelectionWindow.Activate(null, PreviewAvatarUrl);
                    OnAvatarPresetSelectionChanged(FemaleAvatarPresetSelectionWindow.GetCurrentSelectedPreset());
                    break;
            }
        }


        void OnAvatarPresetSelectionChanged(AvatarPreset preset)
        {
            if (preset != null)
            {
                Debug.Log("PreviewAvatarUrl Selection changed: " + preset.ReadyPlayerMeURL);
                PreviewAvatarUrl = preset.ReadyPlayerMeURL;
                bool isSelectedAvatar = preset.ReadyPlayerMeURL == UserAvatarManager.Instance.UserAvatar;
                ChangeConfirmButtonState(isSelectedAvatar);
            }
        }
        void OnPreviewAvatarLoaded(string avatarUrl)
        {
            avatarPreviewLoadingIndicator.SetActive(false);
        }


        protected override void UpdateUI()
        {
            base.UpdateUI();

        }
        
        void OnClickShowMalePresetsBtn()
        {
            Filter = OutfitGenderFilter.Male;
        }
        void OnClickShowFemalePresetsBtn()
        {
            Filter = OutfitGenderFilter.Female;
        }


        void OnClickConfirm()
        {
            UserAvatarManager.Instance.UserAvatar = PreviewAvatarUrl;
            FemaleAvatarPresetSelectionWindow.OnConfirmedSelectedAvatar(PreviewAvatarUrl);
            ChangeConfirmButtonState(true);
            CloseThisPanel();
        }
        
        void ChangeConfirmButtonState(bool buttonState)
        {
            ConfirmAvatarButton.image.color = buttonState ? ConfirmAvatarButtonSelectedColor : ConfirmAvatarButtonUnselectedColor;
            confirmAvatarButtonText.text = buttonState ? ConfirmAvatarButtonSelectedText : ConfirmAvatarButtonUnselectedText;
        }

    }
}