
using System;
using System.Collections.Generic;
using _Colab.Scripts.AssetLibrary;
using UnityEngine;
using UnityEngine.UI;
namespace Colab
{
    /// <summary>
    /// UI window to display multiple avatar presets and select one of them
    /// </summary>
    public class AvatarPresetSelectionUIWindow : UIWindow
    {
        [Header("Scene References")]
        [SerializeField]
        private GridLayoutGroup PresetParent;
        [SerializeField]
        private RectTransform presetPreviewParents;
        [Header("Asset References")]
        [SerializeField]
        private GameObject avatarPresetEntryPrefab;
        [Header("Settings")]
        [SerializeField]
        private OutfitGenderFilter listAvatarManagerPresetsFilter;

        string customAvatarUrl;

        public Action<AvatarPreset> SelectionChanged;

        //internal helper variables
        Dictionary<string, AvatarPreset> avatarPresetLookup = new Dictionary<string, AvatarPreset>();
        Dictionary<string, GameObject> avatarSelectionButton = new Dictionary<string, GameObject>();


        private void Start()
        {
            switch (listAvatarManagerPresetsFilter)
            {
                case OutfitGenderFilter.None:
                    foreach (AvatarPreset preset in UserAvatarManager.Instance.MalePresets)
                    {
                        InstantiatePresetButton(preset.ReadyPlayerMeURL, preset);

                    }
                    foreach (AvatarPreset preset in UserAvatarManager.Instance.FemalePresets)
                    {
                        InstantiatePresetButton(preset.ReadyPlayerMeURL, preset);
                    }
                    break;
                case OutfitGenderFilter.Male:
                    foreach (AvatarPreset preset in UserAvatarManager.Instance.MalePresets)
                    {
                        InstantiatePresetButton(preset.ReadyPlayerMeURL, preset);
                    }
                    break;
                case OutfitGenderFilter.Female:
                    foreach (AvatarPreset preset in UserAvatarManager.Instance.FemalePresets)
                    {
                        InstantiatePresetButton(preset.ReadyPlayerMeURL, preset);
                    }
                    break;

            }

            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.SelectedAvatarChanged, HandleSelectedUserAvatarChangedEvent);
            HandleSelectedUserAvatarChangedEvent(UserAvatarManager.Instance.UserAvatar);
        }
        void HandleSelectedUserAvatarChangedEvent(object newAvatar)
        {
            Debug.Log("HandleSelectedUserAvatarChangedEvent " + ((string)newAvatar));
            if (!string.IsNullOrEmpty(customAvatarUrl) && avatarPresetLookup.ContainsKey(customAvatarUrl))
            {
                Debug.Log("Destroy " + customAvatarUrl);
                Destroy(avatarSelectionButton[customAvatarUrl]);
                avatarPresetLookup.Remove(customAvatarUrl);
                avatarSelectionButton.Remove(customAvatarUrl);
            }

            if (!string.IsNullOrEmpty((string)newAvatar)  && !avatarPresetLookup.ContainsKey((string)newAvatar))
            {
                customAvatarUrl = (string)newAvatar;
                AvatarPreset customAvatarPreset;
                Debug.Log("TryGetAvatarPreset");
                if (UserAvatarManager.Instance.TryGetAvatarPreset(customAvatarUrl, out customAvatarPreset, OnCustomAvatarPresetLoaded))
                {
                    OnCustomAvatarPresetLoaded(customAvatarUrl, customAvatarPreset);
                }

            }
        }

        void OnCustomAvatarPresetLoaded(string avatarURL, AvatarPreset avatarPreset)
        {
            Debug.Log("OnCustomAvatarPresetLoaded");
            if (!avatarPresetLookup.ContainsKey(avatarURL))
            {
                InstantiatePresetButton(avatarURL,avatarPreset);
                if(UserAvatarManager.Instance.UserAvatar == avatarURL)
                {
                    OnClickAvatarPreset(UserAvatarManager.Instance.UserAvatar);
                }
            }
        }

        void InstantiatePresetButton(string presetURL, AvatarPreset preset)
        {
            if(!avatarPresetLookup.ContainsKey(presetURL))
            {
                GameObject tmp = GameObject.Instantiate(avatarPresetEntryPrefab, presetPreviewParents);
                tmp.GetComponent<Button>().onClick.AddListener(() => OnClickAvatarPreset(preset.ReadyPlayerMeURL));
                tmp.AddComponent<HoverEffect>();
                avatarPresetLookup.Add(preset.ReadyPlayerMeURL, preset);
                avatarSelectionButton.Add(preset.ReadyPlayerMeURL, tmp);
                avatarSelectionButton[preset.ReadyPlayerMeURL].GetComponent<Image>().sprite = preset.GetAvatarProfileImage();
                if (presetURL == MainManager.Instance.UserProfileSettings.avatarUrl)
                {
                    tmp.transform.SetAsFirstSibling();
                }
            }
        }



        protected override void OnActivate(UIPanel previousPanel = null, object parameter = null)
        {
            base.OnActivate(previousPanel, parameter);

            OnClickAvatarPreset(UserAvatarManager.Instance.UserAvatar);
        }

        protected override void OnDeactivate()
        {
            base.OnDeactivate();
        }

        void OnClickAvatarPreset(string readyPlayerMeURl)
        {

            Debug.Log("On Click avatar: " + readyPlayerMeURl);
            if (avatarPresetLookup.ContainsKey(readyPlayerMeURl))
            {
                SelectionChanged?.Invoke(avatarPresetLookup[readyPlayerMeURl]);
                //avatarSelectionButton[readyPlayerMeURl].transform.SetAsFirstSibling();
            }
        }

        public void OnConfirmedSelectedAvatar(string readyPlayerMeURl)
        {
            if (avatarPresetLookup.ContainsKey(readyPlayerMeURl))
            {
                avatarSelectionButton[readyPlayerMeURl].transform.SetAsFirstSibling();
            }
        }



        public AvatarPreset GetCurrentSelectedPreset()
        {
            if (avatarPresetLookup.ContainsKey(UserAvatarManager.Instance.UserAvatar))
            {
                return avatarPresetLookup[UserAvatarManager.Instance.UserAvatar];
            }
            return null;
        }

    }
}